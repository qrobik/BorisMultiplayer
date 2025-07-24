using BepInEx;
using BepInEx.Logging;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine;
using BorisMultiplayer.InUnity;
using System;
using System.Reflection;
using ExtraBundle;

namespace BorisMultiplayer;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    private const int MainMenuIndex = 1;

    public static UIElementComponents UIMenuTemplate { get; private set; }

    internal static OwnerView OwnerView { get; private set; }
    internal static MembersView MembersView { get; private set; }
    internal static LeaveLobbyButton LeaveLobbyButton { get; private set; }
    internal static InviteFriendButton InviteFriendButton { get; private set; }

    internal static new ManualLogSource Logger;

    private RectTransform Canvas;
    private RectTransform Menu;
    private RectTransform Play;
    private RectTransform InviteFriend;

    public static void Log(string msg)
    {
        Logger.LogInfo(FormatStringForLog(msg));
    }

    public static void Warn(string msg)
    {
        Logger.LogWarning(FormatStringForLog(msg));
    }

    public static void Error(string msg)
    {
        Logger.LogError(FormatStringForLog(msg));
    }

    private static string FormatStringForLog(string msg) => "[" + DateTime.UtcNow.TimeOfDay + "]" + msg;

    private void Awake()
    {
        Logger = base.Logger;
        Log($"{MyPluginInfo.PLUGIN_GUID} is loaded!");

        foreach (var name in typeof(Plugin).Assembly.GetManifestResourceNames())
        {
            Log(name);
        }

        //Patcher.Patch();

        if (SteamSetupper.Initialized)
        {
            SteamLobby.Initialize();

            SceneManager.activeSceneChanged += SceneChanged;
        }
    }

    private void SceneChanged(Scene lastScene, Scene newScene)
    {
        Log($"Scene ({newScene.name}, {newScene.buildIndex}, '{newScene.path}') is loaded");

        if (newScene.buildIndex == MainMenuIndex)
        {
            GameObject canvasObj = GameObject.Find("Canvas");
            if (canvasObj == null)
            {
                Logger.LogInfo("Unable to get menu canvas object");
            }
            else
            {
                Canvas = canvasObj.transform as RectTransform;
            }

            Menu = canvasObj.transform.Find("Menu") as RectTransform;
            if (Menu == null)
            {
                Logger.LogInfo("Unable to get menu object");
            }
            else
            {
                Menu.anchoredPosition -= new Vector2(17f, 0f);

                Play = GameObject.Find("PLAY").transform as RectTransform;

                var tempButton = Instantiate(Play).GetComponent<Button>();
                tempButton.onClick.m_PersistentCalls.RemoveListener(0);
                UIMenuTemplate = new UIElementComponents(tempButton, tempButton.GetComponent<Text>(), tempButton.transform as RectTransform);

                Play.gameObject.AddComponent<PlayButton>();

                LoadPluginObjects();
            }
        }
    }

    private void LoadPluginObjects()
    {
        GameObject multiplayerCanvasGO = Instantiate(Resources.MultiplayerCanvas);

        var scriptsInfo = multiplayerCanvasGO.GetComponentsInChildren<NeedenScriptInfo>();
        foreach (var scriptInfo in scriptsInfo)
        {
            ScriptInfoToComponent(scriptInfo);
        }
    }

    private Component ScriptInfoToComponent(NeedenScriptInfo info)
    {
        Type scriptType = Type.GetType(info.GetScriptFullName());

        Component component = info.gameObject.AddComponent(scriptType);

        var fields = info.GetFields();
        for (int i = 0; i < fields.Length; i++)
        {
            Field field = fields[i];
            Type fieldType = Type.GetType(field.Type);

            object valueToSet;
            if (field.ReferenceValue == null)
            {
                valueToSet = Convert.ChangeType(field.Value, fieldType);
            }
            else if (field.ReferenceValue is NeedenScriptInfo scriptInfo)
            {
                valueToSet = ScriptInfoToComponent(scriptInfo);
            }
            else
            {
                valueToSet = field.ReferenceValue;
            }

            scriptType.GetField(field.Name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).SetValue(component, valueToSet);
        }

        return component;
    }

    //private static class Patcher
    //{
    //    public static void Patch()
    //    {
    //        var patcher = typeof(Patcher);

    //        var harmony = new Harmony("com.boris.patch");
    //        var exPostfix = patcher.GetMethod(nameof(ExceptionPostfix));
    //        harmony.Patch(typeof(Exception).GetMethod("ToString", BindingFlags.Instance), postfix: new HarmonyMethod(exPostfix));
    //    }

    //    private static void ExceptionPostfix()
    //    {
    //        Console.WriteLine("Line: " + new StackTrace().GetFrame(1).GetFileLineNumber());
    //    }
    //}

    //private void CreatePluginObjects()
    //{
    //    AudioSource sfxMenuClick = GameObject.Find("MainMenu").GetComponent<AudioSource>();
    //    Font arialFont = Canvas.Find("Copyright").GetComponent<Text>().font;

    //    Canvas menuCanvas = GameObject.Find("MenuCanvas").GetComponent<Canvas>();
    //    CanvasScaler menuCs = menuCanvas.GetComponent<CanvasScaler>();
    //    Transform optionsWindow = menuCanvas.transform.Find("OptionsWindow");
    //    Transform quitMenu = menuCanvas.transform.Find("QuitMenu");
    //    RectTransform quit = quitMenu.Find("Quit") as RectTransform;

    //    Logger.LogInfo("The necessary plugin objects have been found");

    //    UIElementComponents OpenMenuButtonUIEC = InstantiateNewUI("MULTIPLAYER", Menu,
    //        new Vector2(200f, Play.rect.size.y),
    //        Play.anchorMin, Play.anchorMax, Play.anchoredPosition + new Vector2(0f, 45.1f),
    //        true, true, GameObject.Find("QUIT").GetComponent<UINAVObject>(), Play.GetComponent<UINAVObject>());

    //    OpenMenuButtonUIEC.RectTransform.pivot = Play.pivot;

    //    OpenMenuButtonUIEC.Text.text = "MULTIPLAYER";

    //    GameObject multiplayerCanvasGO = new GameObject("MultiplayerCanvas");
    //    Canvas multiplayerCanvas = multiplayerCanvasGO.AddComponent<Canvas>();
    //    multiplayerCanvas.renderMode = RenderMode.ScreenSpaceOverlay; 

    //    CanvasScaler multiplayerCanvasScaler = multiplayerCanvasGO.AddComponent<CanvasScaler>();
    //    multiplayerCanvasScaler.matchWidthOrHeight = ;
    //    multiplayerCanvasScaler.

    //    multiplayerCanvasGO.AddComponent<GraphicRaycaster>();

    //    multiplayerCanvasGO.AddComponent<MultiplayerMenuCanvas>();

    //    Transform multiplayerMenu = Instantiate(quitMenu, multiplayerCanvasGO.transform);
    //    multiplayerMenu.gameObject.name = "MultiplayerMenu";
    //    CloseMenu();

    //    Destroy(multiplayerMenu.GetComponent<QuitGame>());

    //    RectTransform menu = multiplayerMenu.transform.Find("Quit") as RectTransform;
    //    menu.gameObject.name = "Menu";
    //    menu.anchoredPosition = Vector2.zero;
    //    menu.pivot = Vector2.one * 0.5f;
    //    menu.anchorMin = Vector2.one * 0.5f;
    //    menu.anchorMax = Vector2.one * 0.5f;
    //    menu.GetComponent<VerticalLayoutGroup>().childForceExpandHeight = true;
    //    menu.GetComponent<Image>().preserveAspect = false;
    //    var menuFitter = menu.GetComponent<ContentSizeFitter>();
    //    menuFitter.horizontalFit = ContentSizeFitter.FitMode.MinSize;
    //    menuFitter.verticalFit = ContentSizeFitter.FitMode.MinSize;

    //    RectTransform menuTitle = menu.Find("Title") as RectTransform;
    //    menuTitle.SetSize(new Vector2(550f, 55f));
    //    Text menuTitleText = menuTitle.GetComponent<Text>();
    //    menuTitleText.text = "MULTIPLAYER MENU";
    //    menuTitleText.alignment = TextAnchor.MiddleCenter;
    //    menuTitleText.fontSize = 50;

    //    Button inviteFriend = menu.Find("YES").GetComponent<Button>();
    //    inviteFriend.gameObject.name = "InviteFriend";
    //    inviteFriend.GetComponent<Text>().fontSize = 35;
    //    RectTransform ifRect = inviteFriend.transform as RectTransform;
    //    ifRect.SetSize(new Vector2(300f, 50f));
    //    InviteFriendButton = inviteFriend.gameObject.AddComponent<InviteFriendButton>();

    //    Button leave = menu.Find("NO").GetComponent<Button>();
    //    leave.gameObject.name = "Leave";
    //    Text leaveText = leave.GetComponent<Text>();
    //    leaveText.fontSize = 35;
    //    RectTransform leaveRect = leave.transform as RectTransform;
    //    leaveRect.SetSize(new Vector2(160f, 50f));
    //    LeaveLobbyButton = leave.gameObject.AddComponent<LeaveLobbyButton>();

    //    inviteFriend.onClick.m_PersistentCalls.Clear();
    //    leave.onClick.m_PersistentCalls.Clear();
    //    inviteFriend.onClick.AddListener(PlayOneShot);
    //    leave.onClick.AddListener(PlayOneShot);

    //    UINAVObject ifNav = inviteFriend.GetComponent<UINAVObject>();
    //    UINAVObject leaveNav = leave.GetComponent<UINAVObject>();

    //    ifNav.Up = leaveNav;
    //    leaveNav.Down = ifNav;

    //    UIElementComponents ownerTitleUIEC = InstantiateNewUI("OwnerTitle", menu,
    //        new Vector2(170f, 40f), Vector2.zero, Vector2.zero, Vector2.zero, false);

    //    ownerTitleUIEC.Text.text = "OWNER: ";
    //    ownerTitleUIEC.Text.fontSize = 40;
    //    ownerTitleUIEC.Text.alignment = TextAnchor.MiddleCenter;
    //    ownerTitleUIEC.Text.color = UINAVManager.Instance.SelectedColor;

    //    UIElementComponents ownerUIEC = InstantiateNewUI("Owner", menu,
    //        new Vector2(170f, 40f), Vector2.zero, Vector2.zero, Vector2.zero, false);

    //    ownerUIEC.Text.fontSize = 30;
    //    ownerUIEC.Text.font = arialFont;
    //    ownerUIEC.Text.alignment = TextAnchor.UpperCenter;
    //    ownerUIEC.Text.color = Color.white;
        

    //    UIElementComponents membersTitleUIEC = InstantiateNewUI("MembersTitle", menu,
    //        new Vector2(170f, 40f), Vector2.zero, Vector2.zero, Vector2.zero, false);

    //    membersTitleUIEC.Text.text = "MEMBERS: ";
    //    membersTitleUIEC.Text.fontSize = 40;
    //    membersTitleUIEC.Text.alignment = TextAnchor.MiddleCenter;
    //    membersTitleUIEC.Text.color = UINAVManager.Instance.SelectedColor;

    //    UIElementComponents membersUIEC = InstantiateNewUI("Members", menu,
    //        new Vector2(490f, 170f), Vector2.zero, Vector2.zero, Vector2.zero, false);

    //    membersUIEC.Text.fontSize = 30;
    //    membersUIEC.Text.font = arialFont;
    //    membersUIEC.Text.alignment = TextAnchor.UpperCenter;
    //    membersUIEC.Text.color = Color.white;

    //    GameObject separationLine = new("SeparationLine");
    //    RectTransform slRect = separationLine.AddComponent<RectTransform>();
    //    slRect.SetSize(new Vector2(500f, 5f));
    //    Image slImage = separationLine.AddComponent<Image>();
    //    slImage.color = new Color(1f, 0.6667f, 0.094117f, 1f);
    //    slRect.SetParent(menu, true);

    //    leaveRect.SetParent(null, true);
    //    ifRect.SetParent(null, true);
    //    leaveRect.SetParent(menu, true);
    //    ifRect.SetParent(menu, true);

    //    UIElementComponents closeUIEC = InstantiateNewUI("CLOSE", menu,
    //        new Vector2(160f, 65f), Vector2.zero, Vector2.zero, Vector2.zero,
    //        true, true, ifNav, leaveNav);

    //    closeUIEC.Text.fontSize = 40;
    //    closeUIEC.Text.text = "CLOSE";
    //    closeUIEC.Text.alignment = TextAnchor.MiddleCenter;

    //    closeUIEC.Button.onClick.AddListener(CloseMenu);
    //    OpenMenuButtonUIEC.Button.onClick.AddListener(OpenMenu);

    //    OwnerView = ownerUIEC.GameObject.AddComponent<OwnerView>();
    //    MembersView = membersUIEC.GameObject.AddComponent<MembersView>();

    //    void OpenMenu()
    //    {
    //        multiplayerMenu.gameObject.SetActive(true);
    //    }
    //    void CloseMenu()
    //    {
    //        multiplayerMenu.gameObject.SetActive(false);
    //    }
    //    void PlayOneShot()
    //    {
    //        sfxMenuClick.PlayOneShot(sfxMenuClick.clip);
    //    }

    //    Logger.LogInfo("The plugin objects have been successfully installed");
    //}

    private UIElementComponents InstantiateNewUI(string name, Transform parent, Vector2 size, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, bool needButton, bool needNav = false, UINAVObject up = null, UINAVObject down = null)
    {
        Button btn = null;
        Text txt = null;

        RectTransform rect = Instantiate(UIMenuTemplate.RectTransform);

        rect.gameObject.name = name;
        rect.SetParent(parent);
        rect.localScale = Play.localScale;

        rect.SetSize(size);

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPosition;

        if (needButton)
        {
            btn = rect.GetComponent<Button>();
        }
        else
        {
            Destroy(rect.GetComponent<Button>());
        }

        if (needNav)
        {
            var uiNav = rect.GetComponent<UINAVObject>();

            uiNav.Up = up;
            uiNav.Down = down;

            up.Down = uiNav;
            down.Up = uiNav;
        }
        else
        {
            Destroy(rect.GetComponent<UINAVObject>());
        }

        txt = rect.GetComponent<Text>();

        return new UIElementComponents(btn, txt, rect);
    }

    public readonly struct UIElementComponents(Button btn, Text txt, RectTransform rect)
    {
        public Button Button { get; } = btn;
        public Text Text { get; } = txt;
        public RectTransform RectTransform { get; } = rect;
        public GameObject GameObject { get; } = rect.gameObject;
    }
}
