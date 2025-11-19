using BepInEx;
using BepInEx.Logging;
using UnityEngine;
using Utilla.Attributes;
using HarmonyLib;
using System;


namespace ModTemplate
{
    [BepInPlugin("com.yourname.yourmod", "ModTemplate", "1.0.0")]
    [BepInProcess("Gorilla Tag.exe")]
    public class ModTemplate : BaseUnityPlugin
    {
        internal static ManualLogSource LoggerInstance;
        bool inModdedRoom = false;

        void Awake()
        {
            LoggerInstance = Logger;
            Logger.LogInfo("ModTemplate loaded!");
        }

        void OnEnable()
        {
            Utilla.Events.GameInitialized += OnGameInitialized;
            HarmonyPatches.ApplyHarmonyPatches();
        }

        void OnDisable()
        {
            Utilla.Events.GameInitialized -= OnGameInitialized;
            HarmonyPatches.RemoveHarmonyPatches();
        }

        void OnGameInitialized(object sender, EventArgs e)
        {
            Logger.LogInfo("Game initialized.");
        }

        [ModdedGamemodeJoin]
        public void OnJoin(string gamemode)
        {
            inModdedRoom = true;
            Logger.LogInfo("Joined modded room.");
        }

        [ModdedGamemodeLeave]
        public void OnLeave(string gamemode)
        {
            inModdedRoom = false;
            Logger.LogInfo("Left modded room.");
        }

        void Update()
        {
            if (!inModdedRoom) return; // check if in a modded room
            Mod.mod();
        }
    }

    internal static class HarmonyPatches
    {
        private static Harmony harmony;

        public static void ApplyHarmonyPatches()
        {
            if (harmony != null) return;
            harmony = new Harmony("com.yourname.yourmod");
            harmony.PatchAll();
        }

        public static void RemoveHarmonyPatches()
        {
            if (harmony == null) return;
            harmony.UnpatchSelf();
        }
    }
}