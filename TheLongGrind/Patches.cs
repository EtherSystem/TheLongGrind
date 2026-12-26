namespace TheLongGrind
{
    // --------------------------------------------------
    // STATS
    // --------------------------------------------------

    internal static class StatPatches
    {
        private static float SleepFactor()
        {
            Rest rest = GameManager.GetRestComponent();
            return rest != null && rest.m_Sleeping ? Bonuses.Factor(UpgradeId.SleepReserves) : 1f;
        }

        // --------------------------------------------------
        // CALORIES
        // --------------------------------------------------

        private static readonly ScaledValue s_MaxCalories = new();

        private static void ScaleMaxCalories(Hunger hunger)
        {
            hunger.m_MaxReserveCalories = (float)s_MaxCalories.Apply(hunger.GetInstanceID(), hunger.m_MaxReserveCalories, Bonuses.Factor(UpgradeId.MaxCalories));
        }

        // Scaled as soon as the save is read, so mods that clamp the calories on load keep the extra ones.
        [HarmonyPatch(typeof(Hunger), nameof(Hunger.Deserialize))]
        private static class Hunger_Deserialize
        {
            private static void Postfix(Hunger __instance)
            {
                ScaleMaxCalories(__instance);
            }
        }

        // Runs before other mods, so only the vanilla burn is measured.
        [HarmonyPatch(typeof(Hunger), nameof(Hunger.Update))]
        private static class Hunger_Update
        {
            private static readonly Refund s_Refund = new();

            private static void Prefix(Hunger __instance, out float __state)
            {
                ScaleMaxCalories(__instance);
                __state = __instance.m_CurrentReserveCalories;
            }

            [HarmonyPriority(Priority.First)]
            private static void Postfix(Hunger __instance, float __state)
            {
                float current = __instance.m_CurrentReserveCalories;
                __instance.m_CurrentReserveCalories = s_Refund.Apply(current, __state - current, Bonuses.Factor(UpgradeId.Calories) * SleepFactor(), 1f);
            }
        }

        // --------------------------------------------------
        // THIRST
        // --------------------------------------------------

        [HarmonyPatch(typeof(Thirst), nameof(Thirst.Update))]
        private static class Thirst_Update
        {
            private static readonly Refund s_Refund = new();

            private static void Prefix(Thirst __instance, out float __state)
            {
                __state = __instance.m_CurrentThirst;
            }

            [HarmonyPriority(Priority.First)]
            private static void Postfix(Thirst __instance, float __state)
            {
                float current = __instance.m_CurrentThirst;
                __instance.m_CurrentThirst = s_Refund.Apply(current, current - __state, Bonuses.Factor(UpgradeId.Thirst) * SleepFactor(), -1f);
            }
        }

        // --------------------------------------------------
        // FATIGUE
        // --------------------------------------------------

        [HarmonyPatch(typeof(Fatigue), nameof(Fatigue.AddFatigue), typeof(float), typeof(FatigueFlags))]
        private static class Fatigue_AddFatigue
        {
            private static void Prefix(ref float fatigueValue)
            {
                if (fatigueValue > 0f) fatigueValue /= Bonuses.Factor(UpgradeId.Fatigue);
            }
        }

        // --------------------------------------------------
        // STAMINA
        // --------------------------------------------------

        [HarmonyPatch(typeof(PlayerMovement), nameof(PlayerMovement.AddSprintStamina))]
        private static class PlayerMovement_AddSprintStamina
        {
            private static void Prefix(ref float stamina)
            {
                if (stamina >= 0f) return;

                stamina /= Bonuses.Factor(UpgradeId.Stamina);
                PlayerMovement_Update.AlreadyReduced = true;
            }
        }

        [HarmonyPatch(typeof(PlayerMovement), nameof(PlayerMovement.Update))]
        private static class PlayerMovement_Update
        {
            private static readonly Refund s_Refund = new();

            internal static bool AlreadyReduced;

            private static void Prefix(PlayerMovement __instance, out float __state)
            {
                __state = __instance.m_SprintStamina;
                AlreadyReduced = false;
            }

            private static void Postfix(PlayerMovement __instance, float __state)
            {
                if (AlreadyReduced) return;

                float current = __instance.m_SprintStamina;
                __instance.m_SprintStamina = s_Refund.Apply(current, __state - current, Bonuses.Factor(UpgradeId.Stamina), 1f);
            }
        }

        // --------------------------------------------------
        // CARRY WEIGHT
        // --------------------------------------------------

        [HarmonyPatch(typeof(Encumber), nameof(Encumber.Update))]
        private static class Encumber_Update
        {
            private static readonly ScaledValue s_Max = new();
            private static readonly ScaledValue s_Exhausted = new();
            private static readonly ScaledValue s_NoSprint = new();
            private static readonly ScaledValue s_NoWalk = new();

            private static void Prefix(Encumber __instance)
            {
                int owner = __instance.GetInstanceID();
                float factor = Bonuses.Factor(UpgradeId.CarryWeight);
                __instance.m_MaxCarryCapacity = Scale(s_Max, owner, __instance.m_MaxCarryCapacity, factor);
                __instance.m_MaxCarryCapacityWhenExhausted = Scale(s_Exhausted, owner, __instance.m_MaxCarryCapacityWhenExhausted, factor);
                __instance.m_NoSprintCarryCapacity = Scale(s_NoSprint, owner, __instance.m_NoSprintCarryCapacity, factor);
                __instance.m_NoWalkCarryCapacity = Scale(s_NoWalk, owner, __instance.m_NoWalkCarryCapacity, factor);
            }

            private static ItemWeight Scale(ScaledValue scaled, int owner, ItemWeight current, float factor)
            {
                return new ItemWeight((long)Math.Round(scaled.Apply(owner, current.m_Units, factor)));
            }
        }

        // --------------------------------------------------
        // COLD
        // --------------------------------------------------

        [HarmonyPatch(typeof(Freezing), nameof(Freezing.Update))]
        private static class Freezing_Update
        {
            private static readonly Refund s_Refund = new();

            private static void Prefix(Freezing __instance, out float __state)
            {
                __state = __instance.m_CurrentFreezing;
            }

            [HarmonyPriority(Priority.First)]
            private static void Postfix(Freezing __instance, float __state)
            {
                float current = __instance.m_CurrentFreezing;
                __instance.m_CurrentFreezing = s_Refund.Apply(current, current - __state, Bonuses.Factor(UpgradeId.HeatLoss), -1f);
            }
        }

        [HarmonyPatch(typeof(Freezing), nameof(Freezing.CalculateBodyTemperature))]
        private static class Freezing_CalculateBodyTemperature
        {
            private static void Postfix(ref float __result)
            {
                float factor = Bonuses.Factor(UpgradeId.Wind);
                Weather weather = GameManager.GetWeatherComponent();
                PlayerManager playerManager = GameManager.GetPlayerManagerComponent();
                if (factor <= 1f || weather == null || playerManager == null) return;

                float windPenalty = -(weather.GetCurrentWindchill() + playerManager.m_WindproofBonusFromClothing);
                if (windPenalty > 0f) __result += windPenalty * (1f - 1f / factor);
            }
        }

        [HarmonyPatch(typeof(Frostbite), nameof(Frostbite.DealFrostbiteDamageToLocation))]
        private static class Frostbite_DealFrostbiteDamageToLocation
        {
            private static void Prefix(ref float damageValue)
            {
                if (damageValue > 0f) damageValue /= Bonuses.Factor(UpgradeId.Frostbite);
            }
        }

        [HarmonyPatch(typeof(ClothingItem), nameof(ClothingItem.IncreaseWetnessPercent))]
        private static class ClothingItem_IncreaseWetnessPercent
        {
            private static void Prefix(ref float wetnessPercentIncrease)
            {
                if (wetnessPercentIncrease > 0f) wetnessPercentIncrease /= Bonuses.Factor(UpgradeId.Wetness);
            }
        }

        // --------------------------------------------------
        // CONDITION
        // --------------------------------------------------

        [HarmonyPatch(typeof(FoodMaxStatBuffManager), nameof(FoodMaxStatBuffManager.GetStatBuff))]
        private static class FoodMaxStatBuffManager_GetStatBuff
        {
            private static void Postfix(FoodMaxStatBuff.StatType stat, ref float __result)
            {
                if (stat == FoodMaxStatBuff.StatType.Condition) __result += Bonuses.ExtraCondition();
                else if (stat == FoodMaxStatBuff.StatType.Stamina) __result += Bonuses.ExtraStamina();
            }
        }

        [HarmonyPatch(typeof(Condition), nameof(Condition.AddHealth), typeof(float), typeof(DamageSource), typeof(bool))]
        private static class Condition_AddHealth
        {
            private static void Prefix(ref float hp, DamageSource cause)
            {
                if (hp > 0f)
                {
                    hp *= Bonuses.Factor(UpgradeId.Recovery);
                    return;
                }

                switch (cause)
                {
                    case DamageSource.Starving:
                    case DamageSource.Dehydrated:
                    case DamageSource.Freezing:
                    case DamageSource.Exhausted:
                        hp /= Bonuses.Factor(UpgradeId.Hardship);
                        break;
                    case DamageSource.Wolf:
                    case DamageSource.Bear:
                    case DamageSource.Cougar:
                        hp /= Bonuses.Factor(UpgradeId.Predators);
                        break;
                    case DamageSource.Falling:
                        hp /= Bonuses.Factor(UpgradeId.Falls);
                        break;
                }
            }
        }

        // --------------------------------------------------
        // AFFLICTIONS
        // --------------------------------------------------

        [HarmonyPatch(typeof(Rest), nameof(Rest.UpdateWhenSleeping))]
        private static class Rest_UpdateWhenSleeping
        {
            private static void Prefix(out List<float> __state)
            {
                __state = SelfTest.ReadRest();
            }

            private static void Postfix(Rest __instance, List<float> __state)
            {
                float factor = Bonuses.Factor(UpgradeId.Healing);
                if (factor <= 1f || !__instance.m_Sleeping) return;

                List<float> vanilla = SelfTest.ReadRest();
                AddRest(GameManager.GetTimeOfDayComponent().GetTODHours(Time.deltaTime) * (factor - 1f));
                SelfTest.RecordRest(__state, vanilla, SelfTest.ReadRest(), factor);
            }

            private static void AddRest(float hours)
            {
                if (GameManager.GetFoodPoisoningComponent().HasFoodPoisoning()) GameManager.GetFoodPoisoningComponent().AddRest(hours);
                if (GameManager.GetDysenteryComponent().HasDysentery()) GameManager.GetDysenteryComponent().AddRest(hours);
                if (GameManager.GetInfectionComponent().HasInfection()) GameManager.GetInfectionComponent().AddRest(hours);
                if (GameManager.GetBrokenRibComponent().HasBrokenRib()) GameManager.GetBrokenRibComponent().AddRest(hours);
                if (GameManager.GetSprainedAnkleComponent().HasSprainedAnkle()) GameManager.GetSprainedAnkleComponent().AddRest(hours);
                if (GameManager.GetSprainedWristComponent().HasSprainedWrist()) GameManager.GetSprainedWristComponent().AddRest(hours);
            }
        }

        // --------------------------------------------------
        // WILDERNESS
        // --------------------------------------------------

        [HarmonyPatch(typeof(Sprains), nameof(Sprains.MaybeSprainWhileMoving))]
        private static class Sprains_MaybeSprainWhileMoving
        {
            private static void Prefix(Sprains __instance, out float __state)
            {
                float factor = Bonuses.Factor(UpgradeId.Sprains);
                __state = __instance.m_CheckSecondsIntervalWhileSprainRisk;
                __instance.m_CheckSecondsIntervalWhileSprainRisk *= factor;
                SelfTest.Record(UpgradeId.Sprains, __state, __instance.m_CheckSecondsIntervalWhileSprainRisk, factor);
            }

            private static void Postfix(Sprains __instance, float __state)
            {
                __instance.m_CheckSecondsIntervalWhileSprainRisk = __state;
            }
        }

        [HarmonyPatch(typeof(BaseAi), nameof(BaseAi.CanSmellSource))]
        private static class BaseAi_CanSmellSource
        {
            private static void Prefix(out float __state)
            {
                Inventory inventory = GameManager.GetInventoryComponent();
                __state = inventory.m_TotalScentIntensity;

                float factor = Bonuses.Factor(UpgradeId.Scent);
                if (factor <= 1f) return;

                float extra = inventory.GetExtraScentIntensity();
                float scent = __state + extra;
                inventory.m_TotalScentIntensity = scent / factor - extra;
                SelfTest.Record(UpgradeId.Scent, scent, scent / factor, factor);
            }

            private static void Postfix(float __state)
            {
                GameManager.GetInventoryComponent().m_TotalScentIntensity = __state;
            }
        }

        // --------------------------------------------------
        // HANDIWORK
        // --------------------------------------------------

        // Runs before other mods, so their own multiplier is applied to the shortened time.
        [HarmonyPatch(typeof(Panel_BreakDown), nameof(Panel_BreakDown.UpdateDurationLabel))]
        private static class Panel_BreakDown_UpdateDurationLabel
        {
            [HarmonyPriority(Priority.First)]
            private static void Postfix(Panel_BreakDown __instance)
            {
                float factor = Bonuses.Factor(UpgradeId.BreakingDown);
                float hours = __instance.m_DurationHours;
                if (factor <= 1f || hours <= 0f) return;

                __instance.m_DurationHours = hours / factor;
                __instance.GetPanelInfo().m_DurationLabel.text = Utils.GetExpandedDurationString(Mathf.RoundToInt(__instance.m_DurationHours * 60f));
                SelfTest.Record(UpgradeId.BreakingDown, hours * 60f, __instance.m_DurationHours * 60f, factor);
            }
        }

        // Runs before other mods, so a mod that reuses the last displayed time does not get it shortened again.
        [HarmonyPatch(typeof(Panel_BodyHarvest), nameof(Panel_BodyHarvest.GetHarvestDurationMinutes))]
        private static class Panel_BodyHarvest_GetHarvestDurationMinutes
        {
            [HarmonyPriority(Priority.First)]
            private static void Postfix(ref float __result)
            {
                float factor = Bonuses.Factor(UpgradeId.Harvesting);
                float minutes = __result;
                __result = minutes / factor;
                SelfTest.Record(UpgradeId.Harvesting, minutes, __result, factor);
            }
        }

        [HarmonyPatch(typeof(Panel_Crafting), nameof(Panel_Crafting.GetModifiedCraftingDuration))]
        private static class Panel_Crafting_GetModifiedCraftingDuration
        {
            [HarmonyPriority(Priority.First)]
            private static void Postfix(ref int __result)
            {
                int minutes = __result;
                __result = Shorten(minutes);
                SelfTest.Record(UpgradeId.Crafting, minutes, __result, Bonuses.Factor(UpgradeId.Crafting));
            }

            internal static int Shorten(int minutes)
            {
                float factor = Bonuses.Factor(UpgradeId.Crafting);
                return factor <= 1f || minutes <= 1 ? minutes : Math.Max(1, Mathf.RoundToInt(minutes / factor));
            }
        }

        // The game has its own copy of the duration to turn the time spent into progress and used materials.
        [HarmonyPatch(typeof(CraftingOperation), nameof(CraftingOperation.GetModifiedCraftingDuration))]
        private static class CraftingOperation_GetModifiedCraftingDuration
        {
            [HarmonyPriority(Priority.First)]
            private static void Postfix(CraftingOperation __instance, ref int __result)
            {
                CraftingOperation? crafting = InterfaceManager.GetPanel<Panel_Crafting>()?.m_CraftingOperation;
                if (crafting != null && crafting.Pointer == __instance.Pointer) __result = Panel_Crafting_GetModifiedCraftingDuration.Shorten(__result);
            }
        }

        [HarmonyPatch(typeof(FireManager), nameof(FireManager.PlayerCalculateFireStartTime))]
        private static class FireManager_PlayerCalculateFireStartTime
        {
            private const float VanillaMargin = 0.5f;

            private static void Postfix(FireStarterItem starter, ref float __result)
            {
                float factor = Bonuses.Factor(UpgradeId.FireStarting);
                if (factor <= 1f || starter == null) return;

                float seconds = __result;
                __result = Mathf.Max(seconds / factor, Mathf.Min(seconds, starter.m_SecondsToIgniteTinder + VanillaMargin));
                SelfTest.Record(UpgradeId.FireStarting, seconds, __result, factor);
            }
        }
    }

    // --------------------------------------------------
    // UNIQUE UPGRADES
    // --------------------------------------------------

    internal static class UniquePatches
    {
        // --------------------------------------------------
        // EMPTY STOMACH
        // --------------------------------------------------

        [HarmonyPatch(typeof(Condition), nameof(Condition.AddHealth), typeof(float), typeof(DamageSource), typeof(bool))]
        private static class Condition_AddHealth
        {
            private static void Prefix(ref float hp, DamageSource cause)
            {
                if (hp < 0f && cause == DamageSource.Starving && UniqueUpgrades.IgnoresHunger()) hp = 0f;
            }
        }

        // --------------------------------------------------
        // SECOND BREATH
        // --------------------------------------------------

        [HarmonyPatch(typeof(PlayerMovement), nameof(PlayerMovement.Update))]
        private static class PlayerMovement_Update
        {
            [HarmonyPriority(Priority.Last)]
            private static void Postfix(PlayerMovement __instance)
            {
                UniqueUpgrades.RefillStamina(__instance);
            }
        }

        // --------------------------------------------------
        // LAST EMBER
        // --------------------------------------------------

        [HarmonyPatch(typeof(Freezing), nameof(Freezing.Update))]
        private static class Freezing_Update
        {
            [HarmonyPriority(Priority.Last)]
            private static void Postfix(Freezing __instance)
            {
                UniqueUpgrades.WarmUp(__instance);
            }
        }

        // --------------------------------------------------
        // NOT TODAY
        // --------------------------------------------------

        // Every death by lack of condition ends here. Drowning gives its own cause of death and is left alone.
        [HarmonyPatch(typeof(Condition), nameof(Condition.PlayerDeath))]
        private static class Condition_PlayerDeath
        {
            private static bool Prefix(Condition __instance, string overrideCauseOfDeath)
            {
                return !UniqueUpgrades.SurviveDeath(__instance, overrideCauseOfDeath);
            }
        }

        // Falling off a cliff stays deadly.
        [HarmonyPatch(typeof(FallDamage), nameof(FallDamage.ApplyFallDamage))]
        private static class FallDamage_ApplyFallDamage
        {
            private static void Prefix(FallDamage __instance)
            {
                if (__instance.m_DieOnNextFall && !__instance.m_FallFromRope) UniqueUpgrades.RememberDeadlyFall();
                SprainSource.FromTerrain = true;
            }

            private static void Finalizer()
            {
                SprainSource.FromTerrain = false;
            }
        }

        // --------------------------------------------------
        // LUCKY STEP
        // --------------------------------------------------

        // Only slopes and falls raise this flag, animal attacks sprain without it.
        // Some mods apply their own sprain after the vanilla method, even when it is skipped.
        // Both limbs are marked as sprained for the time of the call, so they give up too.
        private static class SprainSource
        {
            internal static bool FromTerrain;

            internal static bool Avoid(Il2CppSystem.Collections.Generic.List<int> locations, AfflictionBodyArea left, AfflictionBodyArea right)
            {
                if (!FromTerrain || locations.Count >= 2 || !UniqueUpgrades.AvoidSprain()) return false;

                locations.Add((int)left);
                locations.Add((int)right);
                return true;
            }

            internal static void Restore(Il2CppSystem.Collections.Generic.List<int> locations)
            {
                locations.RemoveAt(locations.Count - 1);
                locations.RemoveAt(locations.Count - 1);
            }
        }

        [HarmonyPatch(typeof(Sprains), nameof(Sprains.MaybeSprainWhileMoving))]
        private static class Sprains_MaybeSprainWhileMoving
        {
            private static void Prefix()
            {
                SprainSource.FromTerrain = true;
            }

            private static void Finalizer()
            {
                SprainSource.FromTerrain = false;
            }
        }

        [HarmonyPatch(typeof(SprainedAnkle), nameof(SprainedAnkle.SprainedAnkleStart))]
        private static class SprainedAnkle_SprainedAnkleStart
        {
            [HarmonyPriority(Priority.First)]
            private static bool Prefix(SprainedAnkle __instance, out bool __state)
            {
                __state = SprainSource.Avoid(__instance.m_Locations, AfflictionBodyArea.FootLeft, AfflictionBodyArea.FootRight);
                return !__state;
            }

            private static void Finalizer(SprainedAnkle __instance, bool __state)
            {
                if (__state) SprainSource.Restore(__instance.m_Locations);
            }
        }

        [HarmonyPatch(typeof(SprainedWrist), nameof(SprainedWrist.SprainedWristStart))]
        private static class SprainedWrist_SprainedWristStart
        {
            [HarmonyPriority(Priority.First)]
            private static bool Prefix(SprainedWrist __instance, out bool __state)
            {
                __state = SprainSource.Avoid(__instance.m_Locations, AfflictionBodyArea.HandLeft, AfflictionBodyArea.HandRight);
                return !__state;
            }

            private static void Finalizer(SprainedWrist __instance, bool __state)
            {
                if (__state) SprainSource.Restore(__instance.m_Locations);
            }
        }

        // --------------------------------------------------
        // CAT'S EYES
        // --------------------------------------------------

        [HarmonyPatch(typeof(Weather), nameof(Weather.IsTooDarkForAction))]
        private static class Weather_IsTooDarkForAction
        {
            private static void Postfix(ActionsToBlock actionBeingChecked, ref bool __result)
            {
                if (__result && UniqueUpgrades.SeesInTheDark(actionBeingChecked)) __result = false;
            }
        }
    }

    // --------------------------------------------------
    // INTERFACE
    // --------------------------------------------------

    internal static class InterfacePatches
    {
        // --------------------------------------------------
        // TOP TABS
        // --------------------------------------------------

        [HarmonyPatch(typeof(MiniTopNav), nameof(MiniTopNav.Show))]
        private static class MiniTopNav_Show
        {
            private static void Prefix(MiniTopNav __instance)
            {
                TreeTab.Ensure(__instance);
            }

            private static void Postfix(MiniTopNav __instance)
            {
                TreeTab.Arrange(__instance);
            }
        }

        [HarmonyPatch(typeof(MiniTopNavButton), nameof(MiniTopNavButton.OnButtonClick))]
        private static class MiniTopNavButton_OnButtonClick
        {
            private static bool Prefix(MiniTopNavButton __instance)
            {
                return TreeTab.AllowVanillaClick(__instance);
            }
        }

        // --------------------------------------------------
        // JOURNAL, HOST OF THE TREE
        // --------------------------------------------------

        [HarmonyPatch(typeof(Panel_Log), nameof(Panel_Log.Enable), typeof(bool))]
        private static class Panel_Log_Enable
        {
            private static void Prefix(bool enable)
            {
                if (!enable) TreeScreen.Close();
            }

            private static void Postfix(Panel_Log __instance, bool enable)
            {
                if (enable && TreeTab.ConsumeRequest()) TreeScreen.Open(__instance);
            }
        }

        [HarmonyPatch(typeof(Panel_Log), nameof(Panel_Log.Update))]
        private static class Panel_Log_Update
        {
            private static bool Prefix(Panel_Log __instance)
            {
                return !TreeScreen.HandleInput(__instance);
            }
        }

        // --------------------------------------------------
        // CONTAINER
        // --------------------------------------------------

        [HarmonyPatch(typeof(Panel_Container), nameof(Panel_Container.Update))]
        private static class Panel_Container_Update
        {
            private static void Postfix(Panel_Container __instance)
            {
                GrinderBar.Refresh(__instance);
            }
        }

        // The world grinder has to exist before the game gives their items back to the containers of the region.
        [HarmonyPatch(typeof(ContainerManager), nameof(ContainerManager.Deserialize), typeof(string), typeof(Il2CppSystem.Collections.Generic.List<GearItem>))]
        private static class ContainerManager_Deserialize
        {
            private static void Prefix()
            {
                WorldGrinder.Ensure();
            }
        }

        // The game builds this text from translation keys that only exist for its own containers.
        [HarmonyPatch(typeof(ContainerInteraction), nameof(ContainerInteraction.GetInteractiveActionText))]
        private static class ContainerInteraction_GetInteractiveActionText
        {
            private static void Postfix(ContainerInteraction __instance, ref string __result)
            {
                if (__instance.m_Container != null && WorldGrinder.Is(__instance.m_Container)) __result = WorldGrinder.DisplayName;
            }
        }

        // --------------------------------------------------
        // ITEM DESCRIPTION
        // --------------------------------------------------

        [HarmonyPatch(typeof(ItemDescriptionPage), nameof(ItemDescriptionPage.BuildItemDescription))]
        private static class ItemDescriptionPage_BuildItemDescription
        {
            private static void Postfix(GearItem gi, ref string __result)
            {
                if (Settings.options.ShowValue && Core.IsAvailable() && Converter.TryConvert(gi, out Conversion conversion))
                {
                    __result += $"\nGrind value: {Economy.Format(conversion.Points)}";
                }
            }
        }

        // --------------------------------------------------
        // CONDITION PERCENTAGE
        // --------------------------------------------------

        [HarmonyPatch(typeof(Condition), nameof(Condition.GetConditionValueForInterfaceDisplay))]
        private static class Condition_GetConditionValueForInterfaceDisplay
        {
            private const int VanillaLimit = 150;

            private static void Postfix(Condition __instance, ref int __result)
            {
                if (__result >= VanillaLimit) __result = Mathf.RoundToInt(100f * __instance.m_CurrentHP / __instance.m_MaxHP);
            }
        }

        // --------------------------------------------------
        // SAVE
        // --------------------------------------------------

        [HarmonyPatch(typeof(SaveGameSystem), nameof(SaveGameSystem.SaveGlobalData))]
        private static class SaveGameSystem_SaveGlobalData
        {
            private static void Postfix()
            {
                GrindSave.Save();
            }
        }
    }

    // --------------------------------------------------
    // CONSOLE
    // --------------------------------------------------

    internal static class ConsolePatches
    {
        // --------------------------------------------------
        // COMMANDS
        // --------------------------------------------------

        private static void PointsCommand()
        {
            if (!Core.IsScenePlayable())
            {
                uConsole.Log("Load a survival save first.");
                return;
            }

            if (uConsole.GetNumParameters() > 0)
            {
                if (!uConsole.NextParameterIsFloat() && !uConsole.NextParameterIsInt())
                {
                    uConsole.Log("Usage: tlg_points <amount>");
                    return;
                }

                float amount = uConsole.GetFloat();
                if (!float.IsFinite(amount)) return;

                GrindSave.State.Points = Math.Max(0.0, GrindSave.State.Points + amount);

                TreeScreen.Refresh();
            }

            uConsole.Log($"Points: {Economy.Format(GrindSave.State.Points)}");
        }

        private static void TestCommand()
        {
            if (!Core.IsScenePlayable())
            {
                uConsole.Log("Load a survival save first.");
                return;
            }

            SelfTest.Request();
            uConsole.Log("Close the console to start the test, then open it again to read the results.");
        }

        private static void FreeCommand()
        {
            Altar.Free = !Altar.Free;
            TreeScreen.Refresh();
            uConsole.Log(Altar.Free ? "Offerings are now free." : "Offerings are asked again.");
        }

        private static void RechargeCommand()
        {
            if (!Core.IsScenePlayable())
            {
                uConsole.Log("Load a survival save first.");
                return;
            }

            UniqueUpgrades.RechargeAll();
            TreeScreen.Refresh();
            uConsole.Log("Unique upgrades are ready.");
        }

        private static void GrinderCommand()
        {
            if (!Core.IsScenePlayable())
            {
                uConsole.Log("Load a survival save first.");
                return;
            }

            if (uConsole.GetNumParameters() != 1 || !uConsole.GetString().Equals("list", StringComparison.OrdinalIgnoreCase))
            {
                uConsole.Log("Usage: tlg_grinder list");
                return;
            }

            foreach (string place in WorldGrinder.DescribePlaces())
            {
                uConsole.Log(place);
                MelonLogger.Msg(place);
            }
        }

        // --------------------------------------------------
        // REGISTRATION
        // --------------------------------------------------

        [HarmonyPatch(typeof(ConsoleManager), nameof(ConsoleManager.Initialize))]
        private static class ConsoleManager_Initialize
        {
            private static void Postfix()
            {
                uConsole.RegisterCommand("tlg_points", (Action)PointsCommand);
                uConsole.RegisterCommand("tlg_test", (Action)TestCommand);
                uConsole.RegisterCommand("tlg_free", (Action)FreeCommand);
                uConsole.RegisterCommand("tlg_recharge", (Action)RechargeCommand);
                uConsole.RegisterCommand("tlg_grinder", (Action)GrinderCommand);
            }
        }
    }

    // --------------------------------------------------
    // TEST
    // --------------------------------------------------

    internal static class SelfTest
    {
        private const float TestFactor = 2f;
        private const float Tolerance = 0.05f;

        private static bool s_Requested;
        private static int s_Passed;
        private static int s_Failed;
        private static int s_Waiting;
        private static double s_RestVanilla;
        private static double s_RestTotal;
        private static double s_RestExpected;
        private static readonly Dictionary<UpgradeId, Measure> s_Measures = new();

        internal static bool IsRunning { get; private set; }

        private readonly record struct Measure(double Normal, double Boosted);

        // --------------------------------------------------
        // REQUEST
        // --------------------------------------------------

        internal static void Request()
        {
            s_Requested = true;
        }

        internal static void Update()
        {
            if (!s_Requested || uConsole.IsOn() || GameManager.m_IsPaused || Time.deltaTime <= 0f || !Core.IsScenePlayable()) return;

            s_Requested = false;
            s_Passed = 0;
            s_Failed = 0;
            s_Waiting = 0;

            Write("----- The Long Grind test -----");

            IsRunning = true;
            try
            {
                TestMetabolism();
                TestEndurance();
                TestCold();
                TestRecovery();
                TestWilderness();
                TestHandiwork();
            }
            finally
            {
                IsRunning = false;
                Bonuses.StopTest();
                GameManager.GetEncumberComponent().Update();
            }

            string summary = $"{s_Passed} OK, {s_Failed} failed, {s_Waiting} to retry";
            Write(summary);
            HUDMessage.AddMessage($"The Long Grind test: {summary}", false, false);
        }

        // --------------------------------------------------
        // METABOLISM
        // --------------------------------------------------

        private static void TestMetabolism()
        {
            Hunger hunger = GameManager.GetHungerComponent();
            Thirst thirst = GameManager.GetThirstComponent();
            Rest rest = GameManager.GetRestComponent();
            float calories = hunger.m_CurrentReserveCalories;
            float water = thirst.m_CurrentThirst;
            bool sleeping = rest.m_Sleeping;

            float Burn()
            {
                hunger.m_CurrentReserveCalories = 100f;
                hunger.Update();

                return 100f - hunger.m_CurrentReserveCalories;
            }

            float Dry()
            {
                thirst.m_CurrentThirst = 1f;
                thirst.Update();

                return thirst.m_CurrentThirst - 1f;
            }

            const string hint = "no drain right now, run it again while walking around";

            try
            {
                TestDrain("Slow Burn", UpgradeId.Calories, Burn, hint);
                TestDrain("Dry Spell", UpgradeId.Thirst, Dry, hint);

                rest.m_Sleeping = true;
                TestDrain("Hibernation, calories", UpgradeId.SleepReserves, Burn, hint);
                TestDrain("Hibernation, water", UpgradeId.SleepReserves, Dry, hint);
            }
            finally
            {
                rest.m_Sleeping = sleeping;
                hunger.m_CurrentReserveCalories = calories;
                thirst.m_CurrentThirst = water;
            }

            float Store()
            {
                hunger.Update();

                return hunger.GetAdjustedMaxReserveCalories();
            }

            try
            {
                Bonuses.StartTest(UpgradeId.MaxCalories, 1f);
                hunger.Update();
                float maximum = hunger.m_MaxReserveCalories;

                Test("Full Belly", UpgradeId.MaxCalories, Store, normal => normal + maximum * (TestFactor - 1f), "max calories");
            }
            finally
            {
                hunger.m_CurrentReserveCalories = calories;
            }
        }

        // --------------------------------------------------
        // ENDURANCE
        // --------------------------------------------------

        private static void TestEndurance()
        {
            Fatigue fatigue = GameManager.GetFatigueComponent();
            PlayerMovement movement = GameManager.GetPlayerMovementComponent();
            Encumber encumber = GameManager.GetEncumberComponent();
            float tired = fatigue.m_CurrentFatigue;
            float stamina = movement.m_SprintStamina;

            float Tire()
            {
                fatigue.m_CurrentFatigue = 50f;
                fatigue.AddFatigue(10f, FatigueFlags.None);

                return fatigue.m_CurrentFatigue - 50f;
            }

            float Exert()
            {
                movement.m_SprintStamina = 20f;
                movement.AddSprintStamina(-10f);

                return 20f - movement.m_SprintStamina;
            }

            float Carry()
            {
                encumber.Update();

                return encumber.GetMaxCarryCapacityKG() / ItemWeight.FromKilograms(1f);
            }

            try
            {
                TestDrain("Second Wind", UpgradeId.Fatigue, Tire, "no fatigue right now");
                TestDrain("Long Stride", UpgradeId.Stamina, Exert, "no stamina used right now");
            }
            finally
            {
                fatigue.m_CurrentFatigue = tired;
                movement.m_SprintStamina = stamina;
            }

            Bonuses.StartTest(UpgradeId.CarryWeight, 1f);
            encumber.Update();
            float capacity = encumber.m_MaxCarryCapacity / ItemWeight.FromKilograms(1f);

            Test("Pack Mule", UpgradeId.CarryWeight, Carry, normal => normal + capacity, "kg");
            Test("Deep Lungs", UpgradeId.MaxStamina, () => movement.CurrentMaxStamina, normal => normal + movement.m_MaxSprintStamina * (TestFactor - 1f), "max stamina");
        }

        // --------------------------------------------------
        // COLD
        // --------------------------------------------------

        private static void TestCold()
        {
            Freezing freezing = GameManager.GetFreezingComponent();
            float cold = freezing.m_CurrentFreezing;

            float Freeze()
            {
                freezing.m_CurrentFreezing = 1f;
                freezing.Update();

                return freezing.m_CurrentFreezing - 1f;
            }

            try
            {
                TestDrain("Thick Skin", UpgradeId.HeatLoss, Freeze, "you are not getting colder, run it again outside in the cold");
            }
            finally
            {
                freezing.m_CurrentFreezing = cold;
            }

            TestFrostbite();

            float wind = -(GameManager.GetWeatherComponent().GetCurrentWindchill() + GameManager.GetPlayerManagerComponent().m_WindproofBonusFromClothing);
            if (wind > 0.1f) Test("Windbreaker", UpgradeId.Wind, freezing.CalculateBodyTemperature, normal => normal + wind * (1f - 1f / TestFactor), "C");
            else Wait("Windbreaker", "no wind chill through your clothes, run it again in the wind");

            TestWetness();
        }

        private static void TestWetness()
        {
            Il2CppSystem.Collections.Generic.List<GearItemObject> items = GameManager.GetInventoryComponent().m_Items;

            for (int i = 0; i < items.Count; i++)
            {
                GearItem item = items[i];
                ClothingItem? clothing = item == null ? null : item.m_ClothingItem;
                if (clothing == null || clothing.m_Waterproofness >= 1f) continue;

                float wet = clothing.m_PercentWet;

                float Soak()
                {
                    clothing.m_PercentWet = 1f;
                    clothing.IncreaseWetnessPercent(10f);

                    return clothing.m_PercentWet - 1f;
                }

                try
                {
                    TestDrain("Dry Layers", UpgradeId.Wetness, Soak, "clothes cannot get wet right now, run it again away from any fire");
                }
                finally
                {
                    clothing.m_PercentWet = wet;
                }

                return;
            }

            Wait("Dry Layers", "carry a piece of clothing that is not waterproof");
        }

        private static void TestFrostbite()
        {
            Frostbite frostbite = GameManager.GetFrostbiteComponent();
            Il2CppSystem.Collections.Generic.List<float> damage = frostbite.m_LocationsCurrentFrostbiteDamage;

            for (int i = 0; i < damage.Count; i++)
            {
                if (frostbite.m_LocationsWithActiveFrostbite.Contains(i) || frostbite.m_LocationsWithFrostbiteRisk.Contains(i)) continue;

                int area = i;
                float current = damage[area];

                float Bite()
                {
                    damage[area] = 1f;
                    frostbite.DealFrostbiteDamageToLocation(1f, (AfflictionBodyArea)area);

                    return damage[area] - 1f;
                }

                try
                {
                    TestDrain("Numb Fingers", UpgradeId.Frostbite, Bite, "frostbite is not active right now");
                }
                finally
                {
                    damage[area] = current;
                }

                return;
            }

            Wait("Numb Fingers", "every body part already has frostbite or a risk");
        }

        // --------------------------------------------------
        // RECOVERY
        // --------------------------------------------------

        private static void TestRecovery()
        {
            Condition condition = GameManager.GetConditionComponent();
            float health = condition.m_CurrentHP;

            float Heal()
            {
                condition.m_CurrentHP = 50f;
                condition.AddHealth(2f, DamageSource.Sleeping, false);

                return condition.m_CurrentHP - 50f;
            }

            try
            {
                Test("Hard To Kill", UpgradeId.Recovery, Heal, normal => normal * TestFactor, "condition", "condition cannot rise right now");
            }
            finally
            {
                condition.m_CurrentHP = health;
            }

            TestHealing();
            TestDamage("Stubborn", UpgradeId.Hardship, DamageSource.Freezing);
            Test("Iron Constitution", UpgradeId.MaxCondition, condition.GetAdjustedMaxHP, normal => normal + 100f * (TestFactor - 1f), "max condition");
        }

        private static void TestHealing()
        {
            if (s_RestVanilla > 0.0) Report("Quick Healer", s_RestVanilla, s_RestTotal, s_RestExpected, "hours of rest");
            else Wait("Quick Healer", "buy one level, sleep with a broken rib or a sprain, then run it again");
        }

        private static void TestDamage(string name, UpgradeId id, DamageSource cause)
        {
            Condition condition = GameManager.GetConditionComponent();
            float health = condition.m_CurrentHP;

            float Hurt()
            {
                condition.m_CurrentHP = 50f;
                condition.AddHealth(-2f, cause, false);

                return 50f - condition.m_CurrentHP;
            }

            try
            {
                TestDrain(name, id, Hurt, "condition cannot drop right now");
            }
            finally
            {
                condition.m_CurrentHP = health;
            }
        }

        internal static List<float> ReadRest()
        {
            List<float> rest = new()
            {
                GameManager.GetFoodPoisoningComponent().m_ElapsedRest,
                GameManager.GetDysenteryComponent().m_ElapsedRest
            };

            Append(rest, GameManager.GetInfectionComponent().m_ElapsedRestList);
            Append(rest, GameManager.GetBrokenRibComponent().m_ElapsedRestList);
            Append(rest, GameManager.GetSprainedAnkleComponent().m_ElapsedRestList);
            Append(rest, GameManager.GetSprainedWristComponent().m_ElapsedRestList);

            return rest;
        }

        private static void Append(List<float> rest, Il2CppSystem.Collections.Generic.List<float> elapsed)
        {
            for (int i = 0; elapsed != null && i < elapsed.Count; i++) rest.Add(elapsed[i]);
        }

        internal static void RecordRest(List<float> before, List<float> vanilla, List<float> after, float factor)
        {
            if (before.Count != vanilla.Count || before.Count != after.Count) return;

            for (int i = 0; i < before.Count; i++)
            {
                double rested = (double)vanilla[i] - before[i];
                if (rested <= 0.0) continue;

                s_RestVanilla += rested;
                s_RestTotal += (double)after[i] - before[i];
                s_RestExpected += rested * factor;
            }
        }

        // --------------------------------------------------
        // WILDERNESS AND HANDIWORK
        // --------------------------------------------------

        private static void TestWilderness()
        {
            TestDamage("Soft Landing", UpgradeId.Falls, DamageSource.Falling);
            TestDamage("Thick Hide", UpgradeId.Predators, DamageSource.Wolf);
            ReportMeasure("Sure Footed", UpgradeId.Sprains, "seconds between two sprain rolls", "walk outside for a few seconds");
            ReportMeasure("Faint Scent", UpgradeId.Scent, "scent", "get near wildlife with fresh meat on you");
        }

        private static void TestHandiwork()
        {
            ReportMeasure("Wrecker", UpgradeId.BreakingDown, "minutes", "look at an object you can break down");
            ReportMeasure("Butcher", UpgradeId.Harvesting, "minutes", "open a carcass and pick something to harvest");
            ReportMeasure("Quick Hands", UpgradeId.Crafting, "minutes", "select a recipe in the crafting menu");
            ReportMeasure("Quick Spark", UpgradeId.FireStarting, "seconds", "start a fire");
        }

        internal static void Record(UpgradeId id, double normal, double boosted, float factor)
        {
            if (factor > 1f && normal > 0.0) s_Measures[id] = new Measure(normal, boosted);
        }

        private static void ReportMeasure(string name, UpgradeId id, string unit, string hint)
        {
            if (!s_Measures.TryGetValue(id, out Measure measure))
            {
                Wait(name, $"buy a few levels, {hint}, then run it again");
                return;
            }

            s_Passed++;
            Write($"OK     {name}: {Number(measure.Normal)} -> {Number(measure.Boosted)} {unit}, last time the game used it");
        }

        // --------------------------------------------------
        // MEASURE
        // --------------------------------------------------

        private static void TestDrain(string name, UpgradeId id, Func<float> measure, string hint)
        {
            Test(name, id, measure, normal => normal / TestFactor, "drain", hint);
        }

        private static void Test(string name, UpgradeId id, Func<float> measure, Func<float, float> expect, string unit, string? hint = null)
        {
            Bonuses.StartTest(id, TestFactor);
            measure();
            float boosted = measure();

            Bonuses.StartTest(id, 1f);
            measure();
            float normal = measure();

            if (hint != null && normal <= 0f) Wait(name, hint);
            else Report(name, normal, boosted, expect(normal), unit);
        }

        // --------------------------------------------------
        // REPORT
        // --------------------------------------------------

        private static void Report(string name, double normal, double boosted, double expected, string unit)
        {
            bool passed = Math.Abs(boosted - expected) <= Math.Abs(expected - normal) * Tolerance;
            if (passed) s_Passed++;
            else s_Failed++;

            Write($"{(passed ? "OK    " : "FAILED")} {name}: {Number(normal)} -> {Number(boosted)} {unit}, expected {Number(expected)}");
        }

        private static void Wait(string name, string hint)
        {
            s_Waiting++;
            Write($"RETRY  {name}: {hint}");
        }

        private static string Number(double value)
        {
            return value.ToString("0.#####", CultureInfo.InvariantCulture);
        }

        private static void Write(string text)
        {
            uConsole.Log(text);
            MelonLogger.Msg(text);
        }
    }
}