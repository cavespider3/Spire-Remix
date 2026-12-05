using BaseLib.Patches.Content;
using BaseLib.Patches.Saves;
using BaseLib.Utils;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.UI;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Modifiers;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Multiplayer.Game.Lobby;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Audio;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;
using MegaCrit.Sts2.Core.Nodes.Screens.ScreenContext;
using MegaCrit.Sts2.Core.Nodes.TopBar;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Managers;
using MegaCrit.Sts2.Core.Saves.Runs;
using Microsoft.VisualBasic.FileIO;
using spiretwist.spiretwistCode.Encounters;
using System.Reflection;

namespace spiretwist.spiretwistCode
{
    //You're recommended but not required to keep all your code in this package and all your assets in the spiretwist folder.
    [ModInitializer(nameof(Initialize))]
    public partial class MainFile : Node
    {
        /// <summary>
        /// Stores the remix level (currently only a toggle in the current version)
        /// </summary>
        public static readonly SavedSpireField<RunState, int> RemixLevel = new(() => 1, "spiretwist-remixLevel");
        

        public const string ModId = "spiretwist"; //At the moment, this is used only for the Logger and harmony names.

        public static Button activator;
        public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } = new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

        public static bool ModeActive = true;

        public static bool RemixActiveInRun => RunManager.Instance.IsInProgress && RunManager.Instance.State is not null && RemixLevel.Get(RunManager.Instance.State) > 0;

        [CustomEnum, KeywordProperties(AutoKeywordPosition.Before)]
        public static CardKeyword Constant;
        public static void Initialize()
        {

            var assembly = Assembly.GetExecutingAssembly();

            //If you want to use scripts defined in your mod for Godot scenes, uncomment the following line.
            Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(assembly);

            Harmony harmony = new(ModId);

            harmony.PatchAll(assembly);
            RunManager.Instance.RunStarted += Instance_RunStarted;
            RunManager.Instance.RoomEntered += Instance_RoomEntered;
           
            RunManager.Instance.ActEntered += Instance_ActEntered;
        }

        private static void Instance_ActEntered()
        {
            if (RunManager.Instance.State.Act.HasSecondBoss)
            {
                MainFile.Logger.Warn("See you soon :)");
                MainFile.Logger.Warn("-Merchant???");
                RunManager.Instance.State.Act.SetSecondBossEncounter(ModelDb.Encounter<SuperMerchantRemixEncounter>());
            }

        }


        private static void Instance_RoomEntered()
        {
            if (RemixActiveInRun && !RunManager.Instance.State.IsCustomGame && RunManager.Instance.State.GameMode != GameMode.Dread)
            {
                RemixTopBarConfig iconConfig = new RemixTopBarConfig(RunManager.Instance.State.Players.Count > 1);
                NRun.Instance.GlobalUi.TopBar.ApplyAscensionIconConfig(iconConfig, "R" + RunManager.Instance.State.AscensionLevel.ToString());
            }

        }

        private static void Instance_RunStarted(RunState obj)
        {
            MainFile.activator.QueueFreeSafely();
            RemixLevel.Set(obj, ModeActive ? 1 : 0);
        }

        public static void SubmenuStack_StackModified()
        {
            if (ActiveScreenContext.Instance.GetCurrentScreen() is not NCharacterSelectScreen) return;
            MainFile.Logger.Warn(ActiveScreenContext.Instance.GetCurrentScreen().GetType().ToString());
            StartRunLobby lobby = (ActiveScreenContext.Instance.GetCurrentScreen() as NCharacterSelectScreen).Lobby;
            if (lobby.GameMode == GameMode.Daily || lobby.GameMode == GameMode.Blitz) return;


            MainFile.Logger.Warn("HAII!!!");
            MainFile.Logger.Warn("attempting to add button");
            MainFile.activator = new();
            MainFile.activator.SetAnchorsPreset(Control.LayoutPreset.CenterTop);
            MainFile.activator.SetOffsetsPreset(Control.LayoutPreset.CenterTop);
            MainFile.activator.CustomMinimumSize = new(64, 64);
            var image = new TextureRect();
            image.Scale = Vector2.One / 4f;
            MainFile.activator.AddChild(image);
            image.Texture = GD.Load<Texture2D>("res://spiretwist/images/atlases/power_atlas.sprites/spiretwist-stonks_power.tres");

            shift();
            var menu = ActiveScreenContext.Instance.GetCurrentScreen();
            MainFile.Logger.Warn(menu.GetType().ToString());
            (ActiveScreenContext.Instance.GetCurrentScreen() as NCharacterSelectScreen).AddChild(MainFile.activator);


            if (lobby.NetService.Type == NetGameType.Singleplayer || lobby.NetService.Type == NetGameType.Host)
            {
                MainFile.activator.Pressed += Activator_ButtonDown;
            }

        }
        public static void shift()
        {
            (MainFile.activator.GetChild(0) as TextureRect).Modulate = MainFile.ModeActive ? new(1, 1, 1) : new(0.5f, 0.5f, 0.5f);
            if (ActiveScreenContext.Instance.GetCurrentScreen() is not NCharacterSelectScreen) return;
            NCharacterSelectScreen lobby = (ActiveScreenContext.Instance.GetCurrentScreen() as NCharacterSelectScreen);
            if (MainFile.ModeActive)
            {
                lobby._ascensionPanel._standardIconHsv.SetShaderParameter(NAscensionPanel._h, 0.7f);
                lobby._ascensionPanel._standardIconHsv.SetShaderParameter(NAscensionPanel._v, 1.0f);
                lobby._ascensionPanel._ascensionLevel.AddThemeColorOverride(NAscensionPanel._fontOutlineTheme, NAscensionPanel._blueLabelOutline);
            }
            else
            {
                if (lobby.Lobby.NetService.Type == NetGameType.Singleplayer)
                {
                    lobby._ascensionPanel.SetFireRed();
                }
                else
                {
                    lobby._ascensionPanel.SetFireBlue();
                }
            }
        }
        private static void Activator_ButtonDown()
        {
            MainFile.ModeActive = !MainFile.ModeActive;
            shift();
        }

    }



    [HarmonyPatch(typeof(NMainMenu))]
    [HarmonyPatch("_Ready")]
    class NAscensionPanelPatcher
    {
        static void Postfix()
        {
            NGame.Instance.MainMenu.SubmenuStack.StackModified += MainFile.SubmenuStack_StackModified;
        }


    }

    [HarmonyPatch(typeof(CardModel), nameof(CardModel.IsTransformable), MethodType.Getter)]
    public static class ConstantCardKeyPatch
    {
        static void Postfix(ref CardModel __instance, ref bool __result)
        {
            if (__result)
            {
                __result = !__instance.Keywords.Contains(MainFile.Constant); // Overrides the returned value
            }

        }

    }
    [HarmonyPatch(typeof(CardSelectCmd), nameof(CardSelectCmd.FromHand))]
    public static class ConstantSelectionCardKeyPatch
    {
        public static void Prefix(ref Func<CardModel,bool>? filter)
        {
            if (filter is null)
                filter = (CardModel x) => !x.Keywords.Contains(MainFile.Constant);
        }

    }

}
