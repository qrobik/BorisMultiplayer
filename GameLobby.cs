using Steamworks;
using System;
using System.Collections.Generic;

namespace BorisMultiplayer
{
    public static class GameLobby
    {
        public static event Action<LobbyCreated_t> LobbyCreated;
        public static event Action<LobbyEnter_t> LobbyEntered;
        public static event Action<LobbyDataUpdate_t > LobbyDataUpdated;
        public static event Action<LobbyChatUpdate_t> LobbyChatUpdated;
        public static event Action<LobbyChatUpdate_t> MemberEntered;
        public static event Action<LobbyChatUpdate_t> MemberLeft;
        public static event Action<LobbyChatUpdate_t> MemberDisconnected;
        public static event Action<LobbyChatUpdate_t> MemberKicked;
        public static event Action<LobbyChatUpdate_t> MemberBanned;

        public static event Action OnLobbySuccessfullyCreated;
        public static event Action OnLobbyLastMemberLeft;

        public static CSteamID LobbyID { get; private set; }

        public static CSteamID OwnerID { get; private set; }

        public static IEnumerable<CSteamID> MembersIDs { get; private set; }

        public static void Create()
        {
            if (_isInitialized)
            {
                Plugin.Logger.LogWarning("Lobby already exists");
            }
            else
            {
                Plugin.Logger.LogInfo("Callbacks are installing");

                _lobbyCreated = Callback<LobbyCreated_t>.Create( new Callback<LobbyCreated_t>.DispatchDelegate(OnCreated));
                _lobbyEnter = Callback<LobbyEnter_t>.Create(new Callback<LobbyEnter_t>.DispatchDelegate(OnEntered));
                _lobbyDataUpdate = Callback<LobbyDataUpdate_t>.Create( new Callback<LobbyDataUpdate_t>.DispatchDelegate(OnDataUpdated));
                _lobbyChatUpdate = Callback<LobbyChatUpdate_t>.Create( new Callback<LobbyChatUpdate_t>.DispatchDelegate(OnChatUpdated));

                Plugin.Logger.LogInfo("Events installed");

                SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, Game.MaxLobbyMembers);

                _isInitialized = true;
            }
        }

        private static Callback<LobbyCreated_t> _lobbyCreated;
        private static Callback<LobbyEnter_t> _lobbyEnter;
        private static Callback<LobbyDataUpdate_t> _lobbyDataUpdate;
        private static Callback<LobbyChatUpdate_t> _lobbyChatUpdate;

        private static bool _isInitialized;

        private static void SetMembersIDs()
        {
            MembersIDs = Set();

            static IEnumerable<CSteamID> Set()
            {
                for (int i = 0; i < SteamMatchmaking.GetNumLobbyMembers(LobbyID); i++)
                {
                    yield return SteamMatchmaking.GetLobbyMemberByIndex(LobbyID, i);
                }
            }
        }

        public static void AssociateGame()
        {
            
        }

        private static void OnCreated(LobbyCreated_t args)
        {
            if (args.m_eResult == EResult.k_EResultOK)
            {
                LobbyID = (CSteamID)args.m_ulSteamIDLobby;

                Plugin.Logger.LogInfo("A lobby has successfully created");
                OnLobbySuccessfullyCreated?.Invoke();
            }
            else
            {
                Plugin.Logger.LogInfo("Lobby creation result: " + args.m_eResult);
            }
        }

        private static void OnGameLobbyJoinRequested(GameLobbyJoinRequested_t args)
        {
            Plugin.Logger.LogInfo("Request to join the lobby");
            SteamMatchmaking.JoinLobby(args.m_steamIDLobby);
        }

        private static void OnEntered(LobbyEnter_t args)
        {
            LobbyID = (CSteamID)args.m_ulSteamIDLobby;

            EChatRoomEnterResponse response = (EChatRoomEnterResponse)args.m_EChatRoomEnterResponse;
            if (response == EChatRoomEnterResponse.k_EChatRoomEnterResponseSuccess)
            {
                Plugin.Logger.LogInfo("You have joined " + SteamFriends.GetFriendPersonaName(SteamMatchmaking.GetLobbyOwner(LobbyID)) + "'s lobby");
            }
            else
            {
                Plugin.Logger.LogInfo("Enter lobby response: " + response);
            }

            SetMembersIDs();
        }

        private static void OnDataUpdated(LobbyDataUpdate_t args)
        {
            Plugin.Logger.LogInfo("The lobby data has updated");
            OwnerID = SteamMatchmaking.GetLobbyOwner(LobbyID);
        }

        private static void OnChatUpdated(LobbyChatUpdate_t args)
        {
            if ((args.m_rgfChatMemberStateChange & (int)EChatMemberStateChange.k_EChatMemberStateChangeEntered) != 0)
                MemberEntered.Invoke(args);
            if ((args.m_rgfChatMemberStateChange & (int)EChatMemberStateChange.k_EChatMemberStateChangeLeft) != 0)
                MemberLeft.Invoke(args);
            if ((args.m_rgfChatMemberStateChange & (int)EChatMemberStateChange.k_EChatMemberStateChangeDisconnected) != 0)
                MemberDisconnected.Invoke(args);
            if ((args.m_rgfChatMemberStateChange & (int)EChatMemberStateChange.k_EChatMemberStateChangeKicked) != 0)
                MemberKicked.Invoke(args);
            if ((args.m_rgfChatMemberStateChange & (int)EChatMemberStateChange.k_EChatMemberStateChangeBanned) != 0)
                MemberBanned.Invoke(args);

            SetMembersIDs();
        }

        private static void OnLobbyMemberEntered(LobbyChatUpdate_t args)
        {
            Plugin.Logger.LogInfo(SteamFriends.GetFriendPersonaName((CSteamID)args.m_ulSteamIDMakingChange) + " has entered the lobby");
        }

        private static void OnLobbyMemberDisconnected(LobbyChatUpdate_t args)
        {
            Plugin.Logger.LogInfo(SteamFriends.GetFriendPersonaName((CSteamID)args.m_ulSteamIDMakingChange) + " has disconnected from the lobby");
        }

        private static void OnLobbyMemberLeft(LobbyChatUpdate_t args)
        {
            Plugin.Logger.LogInfo(SteamFriends.GetFriendPersonaName((CSteamID)args.m_ulSteamIDMakingChange) + " has left from the lobby");
            if (SteamMatchmaking.GetNumLobbyMembers((CSteamID)args.m_ulSteamIDLobby) == 0)
            {
                Plugin.Logger.LogInfo("Last member has left");
                OnLobbyLastMemberLeft?.Invoke();
            }
        }

        //private void OnLobbyGameCreated(Lobby lobby, uint ip, ushort port, SteamId id)
        //{
        //    Plugin.Logger.LogInfo("The game has associated with the lobby, ip: " + ip + "; port: " + port);
        //}
    }
}
