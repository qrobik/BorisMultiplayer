using UnityEngine;

namespace BorisMultiplayer
{
    public static class UnityExtensions
    {
        public static void SetSize(this RectTransform transform, Vector2 newSize)
        {
            Vector2 oldSize = transform.rect.size;
            Vector2 deltaSize = newSize - oldSize;
            transform.offsetMin -= new Vector2(deltaSize.x * transform.pivot.x, deltaSize.y * transform.pivot.y);
            transform.offsetMax += new Vector2(deltaSize.x * (1f - transform.pivot.x), deltaSize.y * (1f - transform.pivot.y));
        }
    }
}
