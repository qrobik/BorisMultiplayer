using Steamworks;
using Steamworks.Data;
using System.Collections.Generic;
using System.Linq;

namespace BorisMultiplayer.Network
{
    public class Server
    {
        private static Server Instance;

        private SteamId[] _clients;

        //private IMessageSender _sender;
        //private IMessageHandler _handler;
        //private IMessageReceiver _receiver;

        public static void Create()
        {
            ;
        }

        private Server(IEnumerable<SteamId> clients)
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