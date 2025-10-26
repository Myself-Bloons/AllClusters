using System;
using System.Linq;
using BTD_Mod_Helper;
using BTD_Mod_Helper.Api.ModOptions;
using BTD_Mod_Helper.Extensions;
using MelonLoader;
using UnityEngine;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Emissions;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using AllCluster;

[assembly: MelonInfo(typeof(AllCluster.Main), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]

namespace AllCluster
{
    public class Main : BloonsTD6Mod
    {
        public static readonly ModSettingBool AllClusterEnabled = new(true)
        {
            displayName = "All Cluster Enabled",
            button = true,
            enabledText = "ON",
            disabledText = "OFF"
        };

        public static readonly ModSettingHotkey ToggleKey = new(KeyCode.F9)
        {
            displayName = "Toggle All Cluster ON/OFF",
            description = "Makes all projectiles split into 8 on contact."
        };

        public override void OnGameModelLoaded(GameModel model)
        {
            if (!AllClusterEnabled) return;

            foreach (var tower in model.towers)
            {
                if (tower == null) continue;
                if (tower.baseId.Contains("Spike")) continue;

                var attacks = tower.GetAttackModels();
                if (attacks.Count == 0) continue;

                foreach (var attack in attacks)
                {
                    if (attack == null || attack.weapons == null) continue;

                    foreach (var weapon in attack.weapons)
                    {
                        if (weapon == null) continue;
                        var proj = weapon.projectile;
                        if (proj == null) continue;

                        var name = attack.name ?? string.Empty;
                        if (name.Contains("Wall of") || name.Contains("Caltrop")) continue;

                        try
                        {
                            if (proj.HasBehavior<CreateProjectileOnContactModel>() &&
                                proj.GetBehaviors<CreateProjectileOnContactModel>().Any(b => b.name == "AllCluster_Mod"))
                                continue;

                            var spawned = proj.Duplicate();
                            var emptyBehaviors = new Il2CppReferenceArray<EmissionBehaviorModel>(0);
                            var arc = new ArcEmissionModel("AllCluster_ArcEmissionModel_", 8, 0f, 360f, emptyBehaviors, false, false);

                            var cluster = new CreateProjectileOnContactModel(
                                "AllCluster_Mod",
                                spawned,
                                arc,
                                true,
                                false,
                                false
                            );

                            proj.AddBehavior(cluster);
                        }
                        catch (Exception)
                        {
                            MelonLogger.Msg($"Failed to add cluster model to {tower.name}");
                        }
                    }
                }
            }

            MelonLogger.Msg("AllCluster: All projectiles split into 8 on contact.");
        }

        public override void OnUpdate()
        {
            if (ToggleKey.JustPressed())
            {
                AllClusterEnabled.SetValueAndSave(!AllClusterEnabled);
                MelonLogger.Msg($"AllCluster: {(AllClusterEnabled ? "ENABLED" : "DISABLED")}");
            }
        }
    }
}
