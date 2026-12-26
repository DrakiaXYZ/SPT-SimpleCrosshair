using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using EFT.UI;
using Il2CppInterop.Runtime.Injection;
using SimpleCrosshair.Config;
using SimpleCrosshair.Patches;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SimpleCrosshair
{
    // the version number here is generated on build and may have a warning if not yet built
    [BepInPlugin("com.mpstark.SimpleCrosshair", "SimpleCrosshair", BuildInfo.Version)]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class Plugin : BasePlugin
    {
        public static Plugin Instance;
        internal static ManualLogSource LogSource { get; private set; }
        public static string Path = System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        public GameObject SimpleCrosshairGO { get; private set; }
        public SimpleCrosshairComponent SimpleCrosshairComponent { get; private set; }

        public override void Load()
        {
            LogSource = Log;
            Instance = this;

            Settings.Init(Config);
            Config.SettingChanged += (x, y) => SimpleCrosshairComponent?.ReadConfig();

            // GetComponentInChildren is called before the first AddComponent, so the type must already be registered
            ClassInjector.RegisterTypeInIl2Cpp<SimpleCrosshairComponent>();

            // patches
            new BattleUIScreenShowPatch().Enable();
            new PlayerLookPatch().Enable();
            new GameWorldRegisterPlayerPatch().Enable();
            new GameWorldUnregisterPlayerPatch().Enable();
            new GesturesMenuShowPatch().Enable();
            new GesturesMenuClosePatch().Enable();
            new MovementContextProcessStateEnterPatch().Enable();

            ModulePatch.Summarise("SimpleCrosshair");
        }

        /// <summary>
        /// Attach the crosshair to the battle ui screen
        /// </summary>
        internal void TryAttachToBattleUIScreen(EftBattleUIScreen screen)
        {
            // if the screen already has the component, don't add it
            if (screen.GetComponentInChildren<SimpleCrosshairComponent>() != null)
            {
                return;
            }

            if (SimpleCrosshairGO != null)
            {
                LogSource.LogWarning($"Attaching new SimpleCrosshairComponent, but one already existed? Maybe old reference.");
                DestroyCrosshair();
            }

            SimpleCrosshairGO = SimpleCrosshairComponent.AttachToBattleUIScreen(screen);
            SimpleCrosshairComponent = SimpleCrosshairGO.GetComponent<SimpleCrosshairComponent>();
        }

        /// <summary>
        /// This destroys the current crosshair
        /// </summary>
        internal void DestroyCrosshair()
        {
            UnityEngine.Object.Destroy(SimpleCrosshairGO);

            SimpleCrosshairGO = null;
            SimpleCrosshairComponent = null;
        }
    }
}
