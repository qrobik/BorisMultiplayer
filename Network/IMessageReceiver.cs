using System;

namespace BorisMultiplayer.Network
{
    public interface IMessageReceiver
    {
        public event Action<byte[]> MessageReceived;
    }
}
