using System.IO;
using UnityEngine;

namespace BorisMultiplayer
{
    public static class Resources
    {
        public static GameObject MultiplayerCanvas => LoadResourceBundleFromMemory("BorisMultiplayer.MultiplayerCanvas.prefab").LoadAsset("MultiplayerCanvas") as GameObject ?? throw new System.Exception("LoadUnityAssetFromMemory returned null!");


        private static AssetBundle LoadResourceBundleFromMemory(string bundle)
        {
            return AssetBundle.LoadFromMemory(GetResourceBytes(bundle));
        }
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
