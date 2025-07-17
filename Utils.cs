using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BorisMultiplayer
{
    public static class Utils
    {
        public static IEnumerator WaitForWithView(Button button, Text text, Func<bool> condition, Action thenDo)
        {
            button.interactable = false;
            text.text = string.Empty;

            while (condition())
            {
                if (text.text.Length == 3)
                {
                    text.text = string.Empty;
                }
                text.text += ".";
                yield return new WaitForSeconds(1f);
            }

            button.interactable = true;

            thenDo();
        }
    }
}
