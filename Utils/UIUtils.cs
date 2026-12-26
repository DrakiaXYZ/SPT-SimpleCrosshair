using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using KeyboardShortcut = BepInEx.Unity.IL2CPP.Configuration.KeyboardShortcut;

namespace SimpleCrosshair.Utils
{
    public static class UIUtils
    {
        public static RectTransform GetRectTransform(this GameObject gameObject)
        {
            return gameObject.transform.TryCast<RectTransform>();
        }

        public static RectTransform GetRectTransform(this Component component)
        {
            return component.transform.TryCast<RectTransform>();
        }

        public static void ResetTransform(this GameObject gameObject)
        {
            gameObject.transform.localPosition = Vector3.zero;
            gameObject.transform.localRotation = Quaternion.identity;
		    gameObject.transform.localScale = Vector3.one;
        }

        public static Tween TweenColor(this Image image, Color to, float duration)
        {
            return image.DOColor(to, duration);
        }

        /// <summary>
        /// KeyboardShortcut.IsPressed is awful and doesn't allow other buttons to be pressed during
        /// </summary>
        public static bool BetterIsPressed(this KeyboardShortcut key)
        {
            if (!Input.GetKey(key.MainKey))
            {
                return false;
            }

            foreach (var modifier in key.Modifiers)
            {
                if (!Input.GetKey(modifier))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
