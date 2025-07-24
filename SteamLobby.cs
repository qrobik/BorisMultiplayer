using BorisMultiplayer.Network;
using Steamworks;
using Steamworks.Data;
using System;

namespace BorisMultiplayer
{
    public static class SteamLobby
    {
        public static event Action LobbyBeingCreated;
        public static event Action LobbySuccessfullyCreated;

        //invoked, when current user left lobby
        public static event Action LobbyLeave;

        public static Lobby Lobby { get; private set; }

        public static bool IsValid => Lobby.Id.IsValid;
        public static bool IsBeingCreated { get; private set; }

        public static bool IsConnectedWithServer { get; private set; }
        public static uint ServerIP { get; private set; }
        public static ushort ServerPort { get; private set; }
        public static SteamId ServerID { get; private set; }

        private static bool _isInitialized;

        public static void Initialize()
        {
            if (_isInitialized)
            {
                Plugin.Log("Lobby is already initialized");
            }
            else
            {
                Plugin.Logger.LogInfo("Initializing lobby");

                SteamMatchmaking.OnLobbyCreated += OnCreated;
                SteamMatchmaking.OnLobbyEntered += OnEntered;
                SteamMatchmaking.OnLobbyDataChanged += OnDataUpdated;
                SteamMatchmaking.OnLobbyMemberJoined += OnLobbyMemberJoined;
                SteamMatchmaking.OnLobbyMemberLeave += OnLobbyMemberLeave;
                SteamMatchmaking.OnLobbyMemberDisconnected += OnLobbyMemberDisconnected;
                SteamMatchmaking.OnLobbyGameCreated += OnLobbyGameCreated;
                //SteamMatchmaking.OnLobbyInvite += OnLobbyInvite;

                SteamFriends.OnGameLobbyJoinRequested += OnGameLobbyJoinRequested;

                _isInitialized = true;

                Plugin.Log("Lobby is initialized");
            }
        }

        public static void Create(int maxMembers)
        {
            if (IsValid)
            {
                Plugin.Log("Lobby is already created");
            }
            else if (_isInitialized)
            {
                if (IsBeingCreated)
                {
                    Plugin.Logger.LogWarning("The lobby is being created");
                }
                else
                {
                    SteamMatchmaking.CreateLobbyAsync(maxMembers);

                    IsBeingCreated = true;
                }
            }
            else
            {
                Initialize();

                Plugin.Log("Creating lobby");

                SteamMatchmaking.CreateLobbyAsync(maxMembers);

                IsBeingCreated = true;
            }
        }

        private static void OnCreated(Result result, Lobby lobby)
        {
            if (result == Result.OK)
            {
                Lobby = lobby;
                IsBeingCreated = false;

                Plugin.Logger.LogInfo("Lobby has successfully created");
                LobbySuccessfullyCreated?.Invoke();
            }
            else
            {
                Plugin.Logger.LogInfo("Lobby creation result: " + result);
            }
        }

        private static void OnGameLobbyJoinRequested(Lobby lobby, SteamId steamId)
        {
            Plugin.Logger.LogInfo("Request to join the lobby");
            SteamMatchmaking.JoinLobbyAsync(lobby.Id);
        }

        private static void OnEntered(Lobby lobby)
        {
            Lobby = lobby;

            Plugin.Log("You have joined " + lobby.Owner.Name + "'s lobby");
        }

        private static void OnDataUpdated(Lobby lobby)
        {
            Plugin.Logger.LogInfo("Lobby data has changed");
        }

        private static void OnLobbyMemberJoined(Lobby lobby, Friend friend)
        {
            Plugin.Log(friend.Name + " has joined the lobby");
        }

        private static void OnLobbyMemberDisconnected(Lobby lobby, Friend friend)
        {
            Plugin.Logger.LogInfo(friend.Name + " has disconnected from the lobby");
        }

        private static void OnLobbyMemberLeave(Lobby lobby, Friend friend)
        {
            Plugin.Logger.LogInfo(friend.Name + " has left from the lobby");
            if (friend.IsMe)
            {
                Plugin.Logger.LogInfo("Current user has left from the lobby");
                LobbyLeave?.Invoke();

                Lobby = new Lobby();
            }
        }

        private static void OnLobbyGameCreated(Lobby lobby, uint ip, ushort port, SteamId id)
        {
            Plugin.Log($"The game has associated with the lobby, lobbyId: {lobby.Id}; ip: {ip}; port: {port}; steamId: {id}");

            IsConnectedWithServer = true;
            ServerIP = ip;
            ServerPort = port;
            ServerID = id;

            Server.Create();
        }
    }
}
