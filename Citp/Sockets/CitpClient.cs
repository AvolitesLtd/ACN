using LXProtocols.Acn;
using LXProtocols.Citp.IO;
using LXProtocols.Citp.Packets;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;

namespace LXProtocols.Citp.Sockets
{
    public class CitpClient : IDisposable
    {
        private TcpClient client = null;

        public event UnhandledExceptionEventHandler UnhandledException;
        public event EventHandler<CitpNewPacketEventArgs> NewPacket;
        public event EventHandler Disconnected;

        public CitpClient(TcpClient client)
        {
            this.client = client;
        }

        public virtual void Start()
        {
            StartRecieve(new CitpRecieveData());
        }

        protected void RaiseDisconnected()
        {
            if (Disconnected != null)
                Disconnected(this, EventArgs.Empty);
        }

        protected void StartRecieve(CitpRecieveData recieveState)
        {
            try
            {
                recieveState.SetLength(recieveState.WritePosition + recieveState.ReadNibble);
                client.Client.BeginReceive(recieveState.GetBuffer(), (int)recieveState.WritePosition, recieveState.ReadNibble, SocketFlags.None, new AsyncCallback(OnRecieve), recieveState);
            }
            catch (Exception ex)
            {
                OnUnhandledException(new ApplicationException("An error ocurred while trying to start receiving CITP.", ex));
            }
        }

        private void OnRecieve(IAsyncResult state)
        {
            CitpPacket newPacket;
            bool restartRecieve = false;

            CitpRecieveData recieveState = (CitpRecieveData)(state.AsyncState);

            try
            {
                lock (this)
                {
                    if (recieveState != null && client != null && client.Connected)
                    {
                        recieveState.SetLength((recieveState.Length - recieveState.ReadNibble) + client.Client.EndReceive(state));

                        if (recieveState.Length > 0 && !IsDisposed())
                        {
                            //We want to start the recieve again to listen for more data.
                            //Only do this when the client is in a position to do so.
                            restartRecieve = true;

                            if (NewPacket != null)
                            {
                                recieveState.WritePosition = recieveState.Length;
                                while (CitpPacketBuilder.TryBuild(recieveState, out newPacket) && newPacket != null)
                                {
                                    CitpTrace.RxPacket((IPEndPoint)client.Client.RemoteEndPoint, newPacket);

                                    //Packet has been read successfully.
                                    NewPacket(this, new CitpNewPacketEventArgs((IPEndPoint)client.Client.LocalEndPoint, (IPEndPoint)client.Client.RemoteEndPoint, newPacket));
                                }
                            }
                        }
                    }
                }

            }
            catch (SocketException)
            {
                //Connect has been closed.
            }
            catch (Exception ex)
            {
                OnUnhandledException(ex);
            }
            finally
            {
                //Attempt to recieve another packet.
                if (restartRecieve)
                    StartRecieve(recieveState);
                else
                    RaiseDisconnected();
            }
        }

        public void BeginSend(CitpPacket citpMessage)
        {
            if (client == null)
                return;

            byte[] buffer = null;
            try
            {
                // Create the memory stream to write the message to
                int bufferSize = citpMessage.GetBufferSize();
                MemoryStream stream;
                if (bufferSize > 0)
                {
                    // If we have a defined buffer size then use that create a stream of that size
                    stream = ArrayPoolHelper.CreateMemoryStream(bufferSize, out buffer);
                }
                else
                {
                    stream = new MemoryStream();
                }

                using (stream)
                using (CitpBinaryWriter writer = new CitpBinaryWriter(stream))
                {

                    citpMessage.WriteData(writer);
                    ((CitpHeader)citpMessage).WriteMessageSize(writer);

                    int size = bufferSize > 0
                        ? (int)stream.Position
                        : (int)stream.Length;

                    SendState state = new SendState()
                    {
                        Socket = client.Client,
                        Buffer = buffer
                    };

                    client.Client.BeginSend(stream.GetBuffer(), 0, size, SocketFlags.None, OnSendCompleted, state);
                }

                CitpTrace.TxPacket((IPEndPoint)client.Client.RemoteEndPoint, citpMessage);
            }
            catch (Exception ex)
            {
                if (buffer != null)
                    ArrayPoolHelper.BufferPool.Return(buffer);

                OnUnhandledException(ex);
            }
        }

        private void OnSendCompleted(IAsyncResult ar)
        {
            SendState state = (SendState)ar.AsyncState;
            try
            {
                state.Socket.EndSendTo(ar);
            }
            catch (Exception ex)
            {
                OnUnhandledException(ex);
            }
            finally
            {
                if (state.Buffer != null)
                    ArrayPoolHelper.BufferPool.Return(state.Buffer);
            }
        }

        protected void OnUnhandledException(Exception ex)
        {
            if (UnhandledException != null) UnhandledException(this, new UnhandledExceptionEventArgs(ex, false));
        }

        private bool disposed = false;

        public bool IsDisposed()
        {
            return disposed;
        }

        public virtual void Dispose()
        {
            disposed = true;

            lock (this)
            {
                if (client != null)
                {
                    client.Close();
                    client = null;
                }
            }
        }
    }
}
