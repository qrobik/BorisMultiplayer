using Steamworks;
using Steamworks.Data;
using System.Collections.Generic;
using System.Linq;

namespace BorisMultiplayer.Network
{
    public class Server
    {
        private static Server Instance;

        private NetAddress[] _clients;

        private IMessageSender _sender;
        private IMessageReceiver _receiver;

        public static void Create(IMessageSender sender, IMessageReceiver receiver)
        {
            SteamNetworkingSockets.ConnectRelay()
        }

        private Server(IEnumerable<NetAddress> clients)
        {
            if (Instance == null)
            {
                Instance = this;

                _clients = clients.ToArray();
            }
            else
            {
                Plugin.Warn("A server is already exists!");
            }
        }
    }
}
