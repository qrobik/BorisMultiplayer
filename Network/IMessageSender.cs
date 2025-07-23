namespace BorisMultiplayer.Network
{
    public interface IMessageSender
    {
        public void SendMessage(byte[] msg);
    }
}