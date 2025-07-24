using System.IO;
using UnityEngine;

namespace BorisMultiplayer
{
    public static class Resources
    {
        private static GameObject _multiplayerCanvas;
        public static GameObject MultiplayerCanvas => _multiplayerCanvas ? _multiplayerCanvas : _multiplayerCanvas = LoadResourceBundleFromMemory("BorisMultiplayer.mp").LoadAsset("MultiplayerCanvas") as GameObject;

        //private static bool _everUsed;

        private static AssetBundle LoadResourceBundleFromMemory(string bundle) => AssetBundle.LoadFromMemory(GetResourceBytes(bundle));
        private static byte[] GetResourceBytes(string name)
        {
            byte[] buffer;

            using (Stream resourceStream = typeof(Resources).Assembly.GetManifestResourceStream(name))
            {
                buffer = new byte[resourceStream.Length];
                resourceStream.Read(buffer, 0, (int)resourceStream.Length);
            }

            return buffer;
        }
    }
}
