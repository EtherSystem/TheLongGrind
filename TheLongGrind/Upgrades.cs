namespace TheLongGrind
{
    internal enum UpgradeId
    {
        Calories,
        Thirst,
        SleepReserves,
        Fatigue,
        Stamina,
        CarryWeight,
        HeatLoss,
        Frostbite,
        Wind,
        Recovery,
        Healing,
        MaxCondition,
        MaxCalories,
        MaxStamina,
        Wetness,
        Hardship,
        Sprains,
        Falls,
        Predators,
        Scent,
        BreakingDown,
        Harvesting,
        Crafting,
        FireStarting
    }

    internal enum UniqueId
    {
        EmptyStomach,
        SecondBreath,
        LastEmber,
        NotToday,
        LuckyStep,
        CatsEyes,
        BringItHome
    }

    internal enum Branch
    {
        Metabolism,
        Endurance,
        Cold,
        Recovery,
        Wilderness,
        Handiwork,
        Camp
    }

    internal sealed class Offering
    {
        internal readonly double Amount;
        internal readonly PriceUnit Unit;
        internal readonly string Name;
        internal readonly string[] Items;

        internal Offering(double amount, PriceUnit unit, string name, params string[] items)
        {
            Amount = amount;
            Unit = unit;
            Name = name;
            Items = items;
        }
    }

    internal abstract class TreeItem
    {
        internal readonly string Key;
        internal readonly Branch Branch;
        internal readonly string Name;
        internal readonly string Description;
        internal readonly string Icon;

        protected TreeItem(string key, Branch branch, string name, string description, string icon)
        {
            Key = key;
            Branch = branch;
            Name = name;
            Description = description;
            Icon = icon;
        }

        internal Offering[] Offerings => UpgradeTree.OfferingsOf(Key);
    }

    internal sealed class Upgrade
    {
        internal readonly UpgradeId Id;
        internal readonly Branch Branch;
        internal readonly int Rank;
        internal readonly bool ReducesDrain;
        internal readonly string Name;
        internal readonly string Description;
        internal readonly string Icon;
        internal readonly Segment[] Segments;

        internal Upgrade(UpgradeId id, Branch branch, int rank, bool reducesDrain, string name, string description, string icon)
        {
            Id = id;
            Branch = branch;
            Rank = rank;
            ReducesDrain = reducesDrain;
            Name = name;
            Description = description;
            Icon = icon;

            Segments = new Segment[Segment.Sizes.Length];
            for (int i = 0; i < Segments.Length; i++) Segments[i] = new Segment(this, i);
        }
    }

    internal sealed class Segment : TreeItem
    {
        internal static readonly int[] Sizes = { 20, 30, 50 };

        internal readonly Upgrade Upgrade;
        internal readonly int Index;
        internal readonly int Size;
        internal readonly int Start;
        internal readonly SegmentPath Path;

        internal Segment(Upgrade upgrade, int index) : base($"{upgrade.Id}{index + 1}", upgrade.Branch, $"{upgrade.Name} {new string('I', index + 1)}", upgrade.Description, upgrade.Icon)
        {
            Upgrade = upgrade;
            Index = index;
            Size = Sizes[index];
            Start = Sizes.Take(index).Sum();
            Path = new SegmentPath(this);
        }
    }

    internal sealed class SegmentPath : TreeItem
    {
        internal readonly Segment Target;

        internal SegmentPath(Segment target) : base(target.Key, target.Branch, $"Path to {target.Name}", "This path is closed. Offer the items below to open it.", "ico_locked")
        {
            Target = target;
        }
    }

    internal sealed class Unique : TreeItem
    {
        internal readonly UniqueId Id;
        internal readonly float RechargeHours;
        internal readonly bool NeedsNewOffering;
        internal readonly int CostFactor;

        internal Unique(UniqueId id, Branch branch, int costFactor, float rechargeHours, bool needsNewOffering, string name, string description, string icon) : base(id.ToString(), branch, name, description, icon)
        {
            Id = id;
            CostFactor = costFactor;
            RechargeHours = rechargeHours;
            NeedsNewOffering = needsNewOffering;
        }
    }

    internal static class UpgradeTree
    {
        internal const int RequiredLevel = 10;
        internal const int MaxLevel = 100;
        internal const int BranchCount = 6;

        internal static readonly Upgrade[] All =
        {
            new(UpgradeId.Calories, Branch.Metabolism, 0, true, "Slow Burn", "You burn fewer calories, whatever you are doing.", "ico_units_calories"),
            new(UpgradeId.Thirst, Branch.Metabolism, 1, true, "Dry Spell", "You get thirsty more slowly.", "ico_status_water1"),
            new(UpgradeId.SleepReserves, Branch.Metabolism, 2, true, "Hibernation", "You burn fewer calories and less water while sleeping. Adds to Slow Burn and Dry Spell.", "ico_tab_sleep1"),
            new(UpgradeId.MaxCalories, Branch.Metabolism, 1, false, "Full Belly", "You can store more calories.", "ico_injury_gorged"),

            new(UpgradeId.Fatigue, Branch.Endurance, 0, true, "Second Wind", "You get tired more slowly.", "ico_status_fatigue1"),
            new(UpgradeId.Stamina, Branch.Endurance, 1, true, "Long Stride", "Sprinting and climbing use less stamina.", "ico_carry"),
            new(UpgradeId.CarryWeight, Branch.Endurance, 2, false, "Pack Mule", "You can carry more weight.", "ico_inventory"),
            new(UpgradeId.MaxStamina, Branch.Endurance, 1, false, "Deep Lungs", "Extra stamina on top of your normal maximum.", "ico_buff_energy"),

            new(UpgradeId.HeatLoss, Branch.Cold, 0, true, "Thick Skin", "You lose warmth more slowly.", "ico_status_cold1"),
            new(UpgradeId.Frostbite, Branch.Cold, 1, true, "Numb Fingers", "Frostbite builds up more slowly.", "ico_clothingSlot_hands"),
            new(UpgradeId.Wind, Branch.Cold, 2, true, "Windbreaker", "The wind chill you feel is weaker.", "ico_clothingStats_wind"),
            new(UpgradeId.Wetness, Branch.Cold, 1, true, "Dry Layers", "Your clothes get wet more slowly.", "ico_clothingStats_waterproofness"),

            new(UpgradeId.Recovery, Branch.Recovery, 0, false, "Hard To Kill", "You recover more condition from every source.", "ico_Status_Condition"),
            new(UpgradeId.Healing, Branch.Recovery, 1, false, "Quick Healer", "Afflictions cured by rest need less sleep.", "ico_healing_buff"),
            new(UpgradeId.MaxCondition, Branch.Recovery, 2, false, "Iron Constitution", "Extra condition on top of your normal maximum.", "ico_injury_brokenrib"),
            new(UpgradeId.Hardship, Branch.Recovery, 1, true, "Stubborn", "You lose less condition from hunger, thirst, cold and exhaustion.", "ico_diagnose"),

            new(UpgradeId.Sprains, Branch.Wilderness, 0, true, "Sure Footed", "You sprain your ankles and wrists less often on slopes.", "ico_sprainProtection_buff"),
            new(UpgradeId.Falls, Branch.Wilderness, 1, true, "Soft Landing", "Falls hurt you less.", "ico_clothingSlot_boots"),
            new(UpgradeId.Predators, Branch.Wilderness, 2, true, "Thick Hide", "Wolves, bears and cougars hurt you less.", "ico_Protection_buff"),
            new(UpgradeId.Scent, Branch.Wilderness, 1, true, "Faint Scent", "The scent of what you carry is weaker, so wildlife smells it from less far.", "ico_crouch"),

            new(UpgradeId.BreakingDown, Branch.Handiwork, 0, true, "Wrecker", "You break down furniture and other objects faster.", "ico_dismantle"),
            new(UpgradeId.Harvesting, Branch.Handiwork, 1, true, "Butcher", "You harvest meat, hides and guts from carcasses faster.", "ico_skills_carcassHarvesting"),
            new(UpgradeId.Crafting, Branch.Handiwork, 2, true, "Quick Hands", "You craft items faster.", "ico_crafting"),
            new(UpgradeId.FireStarting, Branch.Handiwork, 1, true, "Quick Spark", "You start fires faster.", "ico_lightSource_match")
        };

        internal static readonly Unique[] Uniques =
        {
            new(UniqueId.EmptyStomach, Branch.Metabolism, 1000, 168f, false, "Empty Stomach", "Hunger does not hurt you during the first 12 hours of starvation. Recharges in 7 days.", "ico_injury_SourStomach"),
            new(UniqueId.SecondBreath, Branch.Endurance, 1000, 24f, false, "Second Breath", "Your stamina is refilled when it runs out while sprinting. Recharges in 1 day.", "ico_buff_energy"),
            new(UniqueId.LastEmber, Branch.Cold, 1000, 168f, false, "Last Ember", "You get 25% of your warmth back when you start freezing. Recharges in 7 days.", "ico_injury_warmingUp"),
            new(UniqueId.NotToday, Branch.Recovery, 1000, 1440f, true, "Not Today", "A deadly blow leaves you at 5% condition. Recharges in 60 days and needs a new offering.", "icoMap_grave"),
            new(UniqueId.LuckyStep, Branch.Wilderness, 1000, 24f, false, "Lucky Step", "You avoid one sprain from a steep slope or a fall. Does not cover animal attacks. Recharges in 1 day.", "ico_Star"),
            new(UniqueId.CatsEyes, Branch.Handiwork, 1000, 0f, false, "Cat's Eyes", "You can craft and repair in the dark. Always active.", "ico_ToD_moon"),
            new(UniqueId.BringItHome, Branch.Camp, 100, 0f, false, "Bring It Home", "You can choose your own grinder among all containers. The old one keeps working.", "ico_Safehouse")
        };

        private static readonly Dictionary<string, Offering[]> s_Offerings = new()
        {
            ["Calories2"] = new[] { Kilos(5, "Venison (Cooked)", "CookedMeatDeer") },
            ["Calories3"] = new[] { Kilos(10, "Bear Meat (Cooked)", "CookedMeatBear") },
            ["Thirst1"] = new[] { Count(3, "Birch Bark Tea", "BirchbarkTea") },
            ["Thirst2"] = new[] { Count(10, "Birch Bark Tea", "BirchbarkTea") },
            ["Thirst3"] = new[] { Count(10, "Cured Gut", "GutDried") },
            ["SleepReserves1"] = new[] { Count(1, "Cured Black Bear Hide", "BearHide", "BearHideDried") },
            ["SleepReserves2"] = new[] { Count(2, "Cured Black Bear Hide", "BearHide", "BearHideDried") },
            ["SleepReserves3"] = new[] { Count(1, "Bear Skin Bedroll", "BearSkinBedRoll") },
            ["MaxCalories1"] = new[] { Kilos(2, "Rabbit (Cooked)", "CookedMeatRabbit") },
            ["MaxCalories2"] = new[] { Kilos(10, "Rainbow Trout (Cooked)", "CookedRainbowTrout") },
            ["MaxCalories3"] = new[] { Kilos(10, "Moose Meat (Cooked)", "CookedMeatMoose") },
            ["EmptyStomach"] = new[] { Kilos(10, "Venison (Cooked)", "CookedMeatDeer"), Kilos(10, "Wolf Meat (Cooked)", "CookedMeatWolf"), Kilos(10, "Bear Meat (Cooked)", "CookedMeatBear"), Kilos(10, "Moose Meat (Cooked)", "CookedMeatMoose"), Kilos(10, "Rabbit (Cooked)", "CookedMeatRabbit"), Kilos(10, "Ptarmigan (Cooked)", "CookedMeatPtarmigan") },

            ["Fatigue2"] = new[] { Count(5, "Cured Rabbit Pelt", "RabbitPelt", "RabbitPeltDried") },
            ["Fatigue3"] = new[] { Count(3, "Cured Deer Hide", "LeatherHide", "LeatherHideDried") },
            ["Stamina1"] = new[] { Count(1, "Cured Deer Hide", "LeatherHide", "LeatherHideDried") },
            ["Stamina2"] = new[] { Count(1, "Deerskin Boots", "DeerSkinBoots") },
            ["Stamina3"] = new[] { Count(1, "Deerskin Pants", "DeerSkinPants") },
            ["CarryWeight1"] = new[] { Count(10, "Cured Leather", "LeatherDried") },
            ["CarryWeight2"] = new[] { Count(1, "Moose-Hide Satchel", "MooseHideBag") },
            ["CarryWeight3"] = new[] { Count(2, "Cured Moose Hide", "MooseHide", "MooseHideDried") },
            ["MaxStamina1"] = new[] { Count(10, "Crow Feather", "CrowFeather") },
            ["MaxStamina2"] = new[] { Count(2, "Cured Wolf Pelt", "WolfPelt", "WolfPeltDried") },
            ["MaxStamina3"] = new[] { Count(1, "Wolfskin Pants", "WolfSkinPant") },
            ["SecondBreath"] = new[] { Count(1, "Moose-Hide Satchel", "MooseHideBag"), Count(1, "Wolfskin Coat", "WolfSkinCape"), Count(1, "Deerskin Boots", "DeerSkinBoots") },

            ["HeatLoss2"] = new[] { Count(2, "Cured Deer Hide", "LeatherHide", "LeatherHideDried") },
            ["HeatLoss3"] = new[] { Count(1, "Cured Black Bear Hide", "BearHide", "BearHideDried") },
            ["Frostbite1"] = new[] { Count(3, "Cured Rabbit Pelt", "RabbitPelt", "RabbitPeltDried") },
            ["Frostbite2"] = new[] { Count(1, "Rabbitskin Mitts", "RabbitSkinMittens") },
            ["Frostbite3"] = new[] { Count(1, "Rabbitskin Hat", "RabbitskinHat"), Count(1, "Rabbitskin Mitts", "RabbitSkinMittens") },
            ["Wind1"] = new[] { Count(2, "Cured Wolf Pelt", "WolfPelt", "WolfPeltDried") },
            ["Wind2"] = new[] { Count(1, "Wolfskin Coat", "WolfSkinCape") },
            ["Wind3"] = new[] { Count(1, "Moose-Hide Cloak", "MooseHideCloak") },
            ["Wetness1"] = new[] { Count(4, "Cured Leather", "LeatherDried") },
            ["Wetness2"] = new[] { Kilos(5, "Animal Fat", "AnimalFat") },
            ["Wetness3"] = new[] { Count(1, "Cured Moose Hide", "MooseHide", "MooseHideDried") },
            ["LastEmber"] = new[] { Count(1, "Bearskin Coat", "BearSkinCoat"), Count(30, "Coal", "Coal") },

            ["Recovery2"] = new[] { Count(10, "Bandage", "HeavyBandage"), Count(10, "Birch Bark Tea", "BirchbarkTea") },
            ["Recovery3"] = new[] { Count(1, "Cured Black Bear Hide", "BearHide", "BearHideDried") },
            ["Healing1"] = new[] { Count(5, "Old Man's Beard Lichen", "OldMansBeardHarvested") },
            ["Healing2"] = new[] { Count(5, "Old Man's Beard Wound Dressing", "OldMansBeardDressing") },
            ["Healing3"] = new[] { Count(15, "Old Man's Beard Wound Dressing", "OldMansBeardDressing") },
            ["MaxCondition1"] = new[] { Count(10, "Cured Gut", "GutDried") },
            ["MaxCondition2"] = new[] { Count(1, "Cured Moose Hide", "MooseHide", "MooseHideDried") },
            ["MaxCondition3"] = new[] { Count(2, "Cured Black Bear Hide", "BearHide", "BearHideDried") },
            ["Hardship1"] = new[] { Count(1, "Cured Wolf Pelt", "WolfPelt", "WolfPeltDried") },
            ["Hardship2"] = new[] { Count(3, "Cured Wolf Pelt", "WolfPelt", "WolfPeltDried") },
            ["Hardship3"] = new[] { Count(5, "Cured Wolf Pelt", "WolfPelt", "WolfPeltDried") },
            ["NotToday"] = new[] { Count(1, "Cured Black Bear Hide", "BearHide", "BearHideDried"), Count(1, "Cured Moose Hide", "MooseHide", "MooseHideDried"), Count(10, "Old Man's Beard Wound Dressing", "OldMansBeardDressing") },

            ["Sprains2"] = new[] { Count(5, "Cured Leather", "LeatherDried") },
            ["Sprains3"] = new[] { Count(1, "Deerskin Boots", "DeerSkinBoots") },
            ["Falls1"] = new[] { Count(10, "Ptarmigan Down", "PtarmiganFeathers") },
            ["Falls2"] = new[] { Count(20, "Ptarmigan Down", "PtarmiganFeathers") },
            ["Falls3"] = new[] { Count(10, "Cured Rabbit Pelt", "RabbitPelt", "RabbitPeltDried") },
            ["Predators1"] = new[] { Count(3, "Cured Wolf Pelt", "WolfPelt", "WolfPeltDried") },
            ["Predators2"] = new[] { Count(1, "Cured Black Bear Hide", "BearHide", "BearHideDried") },
            ["Predators3"] = new[] { Count(1, "Bearskin Coat", "BearSkinCoat") },
            ["Scent1"] = new[] { Count(10, "Old Man's Beard Lichen", "OldMansBeardHarvested") },
            ["Scent2"] = new[] { Count(10, "Cured Gut", "GutDried") },
            ["Scent3"] = new[] { Count(3, "Cured Wolf Pelt", "WolfPelt", "WolfPeltDried") },
            ["LuckyStep"] = new[] { Count(1, "Moose-Hide Cloak", "MooseHideCloak"), Count(1, "Deerskin Boots", "DeerSkinBoots"), Count(10, "Cured Gut", "GutDried") },

            ["BreakingDown2"] = new[] { Count(10, "Scrap Metal", "ScrapMetal") },
            ["BreakingDown3"] = new[] { Count(30, "Scrap Metal", "ScrapMetal") },
            ["Harvesting1"] = new[] { Count(5, "Cured Gut", "GutDried") },
            ["Harvesting2"] = new[] { Count(3, "Improvised Knife", "KnifeImprovised") },
            ["Harvesting3"] = new[] { Count(5, "Improvised Hatchet", "HatchetImprovised") },
            ["Crafting1"] = new[] { Count(3, "Survival Bow", "Bow") },
            ["Crafting2"] = new[] { Count(20, "Simple Arrow", "Arrow") },
            ["Crafting3"] = new[] { Count(1, "Bearskin Coat", "BearSkinCoat") },
            ["FireStarting1"] = new[] { Count(20, "Cat Tail Head", "CattailTinder") },
            ["FireStarting2"] = new[] { Count(10, "Prepared Birch Bark", "BirchbarkPrepared") },
            ["FireStarting3"] = new[] { Count(40, "Coal", "Coal") },
            ["CatsEyes"] = new[] { Count(1, "Wolfskin Coat", "WolfSkinCape"), Count(1, "Wolfskin Hat", "WolfSkinHat"), Count(40, "Coal", "Coal") },

            ["BringItHome"] = new[] { Count(30, "Scrap Metal", "ScrapMetal"), Count(20, "Reclaimed Wood", "ReclaimedWoodB"), Count(10, "Cured Leather", "LeatherDried") }
        };

        internal static readonly Segment[] Segments = All.SelectMany(upgrade => upgrade.Segments).ToArray();

        private static Offering Count(int amount, string name, params string[] items)
        {
            return new Offering(amount, PriceUnit.Count, name, items);
        }

        private static Offering Kilos(int amount, string name, params string[] items)
        {
            return new Offering(amount, PriceUnit.Kilogram, name, items);
        }

        internal static Offering[] OfferingsOf(string key)
        {
            return s_Offerings.TryGetValue(key, out Offering[]? offerings) ? offerings : Array.Empty<Offering>();
        }

        internal static Upgrade RootOf(Branch branch)
        {
            return Array.Find(All, upgrade => upgrade.Branch == branch && upgrade.Rank == 0)!;
        }

        internal static Segment? SourceOf(Segment segment)
        {
            if (segment.Index > 0) return segment.Upgrade.Segments[segment.Index - 1];

            return segment.Upgrade.Rank == 0 ? null : RootOf(segment.Branch).Segments[segment.Upgrade.Rank - 1];
        }

        internal static IEnumerable<Segment> TargetsOf(Segment segment)
        {
            return Segments.Where(other => SourceOf(other) == segment);
        }

        internal static Upgrade[] RequiredBy(Unique unique)
        {
            return All.Where(upgrade => upgrade.Branch == unique.Branch && upgrade.Rank is 0 or 2).ToArray();
        }

        internal static Unique UniqueOf(Branch branch)
        {
            return Array.Find(Uniques, unique => unique.Branch == branch)!;
        }
    }

    internal static class Economy
    {
        private const int FirstLevelCost = 100;

        internal static double CostOf(Unique unique)
        {
            return (double)FirstLevelCost * unique.CostFactor;
        }

        internal static double CostOf(Segment segment, int level)
        {
            return CostOf(FirstLevelCost, Settings.options.CostIncrease, segment.Upgrade.Rank, segment.Start + level);
        }

        internal static double CostOf(int firstLevelCost, int growthPercent, int rank, int level)
        {
            return Math.Round(firstLevelCost * Math.Pow(2, rank) * Math.Pow(1.0 + growthPercent / 100.0, level - 1));
        }

        internal static bool IsOpen(Segment segment)
        {
            return UpgradeTree.SourceOf(segment) == null || GrindSave.GetLevel(segment) > 0 || GrindSave.State.OpenPaths.Contains(segment.Key);
        }

        internal static bool CanOpen(Segment segment)
        {
            Segment? source = UpgradeTree.SourceOf(segment);
            return source != null && !IsOpen(segment) && GrindSave.GetLevel(source) >= UpgradeTree.RequiredLevel;
        }

        internal static bool IsMaxed(Segment segment)
        {
            return GrindSave.GetLevel(segment) >= segment.Size;
        }

        internal static bool IsMaxed(Upgrade upgrade)
        {
            return GrindSave.GetLevel(upgrade) >= UpgradeTree.MaxLevel;
        }

        internal static bool CanBuy(Segment segment)
        {
            return IsOpen(segment) && !IsMaxed(segment) && GrindSave.State.Points >= CostOf(segment, GrindSave.GetLevel(segment) + 1);
        }

        internal static int Buy(Segment segment, int maxLevels)
        {
            float extraCondition = Bonuses.ExtraCondition();
            int bought = 0;
            while (bought < maxLevels && CanBuy(segment))
            {
                int next = GrindSave.GetLevel(segment) + 1;
                GrindSave.State.Points -= CostOf(segment, next);
                GrindSave.SetLevel(segment, next);
                bought++;
            }

            if (bought == 0) return 0;

            Bonuses.Invalidate();
            GiveExtraCondition(Bonuses.ExtraCondition() - extraCondition);

            return bought;
        }

        private static void GiveExtraCondition(float amount)
        {
            FoodMaxStatBuffManager buffs = FoodMaxStatBuffManager.Instance;
            if (amount > 0f && buffs != null) buffs.AddStatValue(FoodMaxStatBuff.StatType.Condition, amount);
        }

        internal static void Earn(double points)
        {
            GrindSave.State.Points += points;
            GrindSave.State.TotalEarned += points;
        }

        internal static string DescribeNextLevel(Segment segment)
        {
            if (IsMaxed(segment)) return "Segment completed";

            return $"Next level: {Format(CostOf(segment, GrindSave.GetLevel(segment) + 1))} points";
        }

        internal static string DescribeNextBonus(Segment segment)
        {
            int level = GrindSave.GetLevel(segment.Upgrade);
            string current = DescribeBonus(segment.Upgrade, level);

            return IsMaxed(segment) ? current : $"{current}  >  {DescribeBonus(segment.Upgrade, level + 1)}";
        }

        internal static string Format(double points)
        {
            double floored = Math.Floor(points * 10.0 + 1e-6) / 10.0;
            if (floored >= 1e12) return floored.ToString("0.00E+0", CultureInfo.InvariantCulture);

            if (floored >= 1e9) return (floored / 1e9).ToString("0.00", CultureInfo.InvariantCulture) + "B";

            if (floored >= 1e6) return (floored / 1e6).ToString("0.00", CultureInfo.InvariantCulture) + "M";

            return floored.ToString(floored < 100 ? "0.#" : "#,0", CultureInfo.InvariantCulture);
        }

        internal static string DescribeBonus(Upgrade upgrade, int level)
        {
            double factor = Bonuses.FactorAt(level);
            double percent = upgrade.ReducesDrain ? (1.0 / factor - 1.0) * 100.0 : (factor - 1.0) * 100.0;
            string text = Math.Abs(percent).ToString("0.0", CultureInfo.InvariantCulture) + "%";
            return level == 0 ? text : (percent < 0 ? "-" : "+") + text;
        }
    }

    internal static class Bonuses
    {
        private const float BonusPerLevel = 0.005f;

        private static readonly float[] s_Factors = Enumerable.Repeat(1f, UpgradeTree.All.Length).ToArray();
        private static bool s_Valid;
        private static bool s_Testing;
        private static UpgradeId s_TestId;
        private static float s_TestFactor;

        internal static void Invalidate()
        {
            s_Valid = false;
        }

        internal static void Reset()
        {
            Array.Fill(s_Factors, 1f);
            s_Valid = false;
        }

        internal static float Factor(UpgradeId id)
        {
            if (s_Testing) return id == s_TestId ? s_TestFactor : 1f;
            if (!s_Valid && Core.IsScenePlayable()) Rebuild();

            return s_Factors[(int)id];
        }

        internal static float ExtraCondition()
        {
            return (Factor(UpgradeId.MaxCondition) - 1f) * 100f;
        }

        internal static float ExtraStamina()
        {
            PlayerMovement movement = GameManager.GetPlayerMovementComponent();
            return movement == null ? 0f : (Factor(UpgradeId.MaxStamina) - 1f) * movement.m_MaxSprintStamina;
        }

        internal static float FactorAt(int level)
        {
            return 1f + level * BonusPerLevel;
        }

        private static void Rebuild()
        {
            foreach (Upgrade upgrade in UpgradeTree.All)
            {
                s_Factors[(int)upgrade.Id] = FactorAt(GrindSave.GetLevel(upgrade));
            }

            s_Valid = true;
        }

        internal static void StartTest(UpgradeId id, float factor)
        {
            s_Testing = true;
            s_TestId = id;
            s_TestFactor = factor;
        }

        internal static void StopTest()
        {
            s_Testing = false;
        }
    }

    internal static class UniqueUpgrades
    {
        private const double HungerFreeHours = 12.0;
        private const float WarmthShare = 0.25f;
        private const float SurvivalShare = 0.05f;
        private const float StruggleGrace = 3f;
        private const float DeadlyFallMemory = 1f;

        private static bool s_SurvivedStruggle;
        private static float s_LastStruggleTime = float.NegativeInfinity;
        private static float s_DeadlyFallTime = float.NegativeInfinity;

        private static double Now => GameManager.GetTimeOfDayComponent().GetHoursPlayedNotPaused();

        private static UniqueState? StateOf(Unique unique)
        {
            return GrindSave.State.Uniques.TryGetValue(unique.Key, out UniqueState? state) ? state : null;
        }

        internal static Unique Find(UniqueId id)
        {
            return UpgradeTree.Uniques[(int)id];
        }

        internal static bool IsReachable(Unique unique)
        {
            return UpgradeTree.RequiredBy(unique).All(Economy.IsMaxed);
        }

        internal static bool IsOwned(Unique unique)
        {
            return StateOf(unique) != null;
        }

        internal static bool NeedsOffering(Unique unique)
        {
            UniqueState? state = StateOf(unique);
            return state == null ? !GrindSave.State.OpenPaths.Contains(unique.Key) : state.Spent;
        }

        internal static bool CanBuy(Unique unique)
        {
            return !IsOwned(unique) && IsReachable(unique) && !NeedsOffering(unique) && GrindSave.State.Points >= Economy.CostOf(unique);
        }

        internal static bool Buy(Unique unique)
        {
            if (!CanBuy(unique)) return false;

            GrindSave.State.Points -= Economy.CostOf(unique);
            GrindSave.State.OpenPaths.Remove(unique.Key);
            GrindSave.State.Uniques[unique.Key] = new UniqueState();

            return true;
        }

        internal static void Restore(Unique unique)
        {
            UniqueState? state = StateOf(unique);
            if (state == null) GrindSave.State.OpenPaths.Add(unique.Key);
            else state.Spent = false;
        }

        internal static void RechargeAll()
        {
            foreach (UniqueState state in GrindSave.State.Uniques.Values)
            {
                state.UsedAt = null;
                state.Spent = false;
            }
        }

        internal static double HoursLeft(Unique unique)
        {
            double? usedAt = StateOf(unique)?.UsedAt;
            if (usedAt == null) return 0.0;

            double elapsed = Now - usedAt.Value;
            return elapsed < 0.0 ? 0.0 : Math.Max(0.0, unique.RechargeHours - elapsed);
        }

        internal static string DescribeTimeLeft(Unique unique)
        {
            double hours = HoursLeft(unique);
            if (hours < 1.0) return "Ready in less than an hour";

            int total = (int)Math.Floor(hours);
            string days = total >= 24 ? Pluralize(total / 24, "day") : string.Empty;
            string rest = total % 24 > 0 ? Pluralize(total % 24, "hour") : string.Empty;

            return $"Ready in {days}{(days != string.Empty && rest != string.Empty ? " " : string.Empty)}{rest}";
        }

        private static string Pluralize(int count, string unit)
        {
            return $"{count} {unit}{(count > 1 ? "s" : string.Empty)}";
        }

        internal static float ProgressOf(Unique unique)
        {
            if (!IsOwned(unique)) return 0f;

            return unique.RechargeHours <= 0f ? 1f : 1f - (float)(HoursLeft(unique) / unique.RechargeHours);
        }

        private static bool IsActive(Unique unique)
        {
            return !SelfTest.IsRunning && Core.IsScenePlayable() && IsOwned(unique);
        }

        private static bool TryUse(UniqueId id, string message)
        {
            Unique unique = Find(id);
            if (!IsActive(unique) || NeedsOffering(unique) || HoursLeft(unique) > 0.0) return false;

            UniqueState state = StateOf(unique)!;
            state.UsedAt = Now;
            state.Spent = unique.NeedsNewOffering;
            HUDMessage.AddMessage($"{unique.Name}: {message}", false, true);

            return true;
        }

        internal static bool IgnoresHunger()
        {
            Unique unique = Find(UniqueId.EmptyStomach);
            if (!IsActive(unique)) return false;

            double? usedAt = StateOf(unique)!.UsedAt;
            double elapsed = usedAt == null ? double.PositiveInfinity : Now - usedAt.Value;

            return elapsed is >= 0.0 and < HungerFreeHours || TryUse(UniqueId.EmptyStomach, "hunger cannot hurt you for 12 hours");
        }

        internal static void RefillStamina(PlayerMovement movement)
        {
            if (movement.m_SprintStamina <= 0f && GameManager.GetPlayerManagerComponent().PlayerIsSprinting() && TryUse(UniqueId.SecondBreath, "your stamina is back"))
            {
                movement.m_SprintStamina = movement.CurrentMaxStamina;
            }
        }

        internal static void WarmUp(Freezing freezing)
        {
            if (freezing.IsFreezing() && TryUse(UniqueId.LastEmber, "you feel warmer"))
            {
                freezing.m_CurrentFreezing = Mathf.Max(0f, freezing.m_CurrentFreezing - freezing.m_MaxFreezing * WarmthShare);
            }
        }

        internal static bool AvoidSprain()
        {
            return TryUse(UniqueId.LuckyStep, "you avoided a sprain");
        }

        internal static bool SeesInTheDark(ActionsToBlock action)
        {
            return action is ActionsToBlock.Crafting or ActionsToBlock.Repair && IsActive(Find(UniqueId.CatsEyes));
        }

        internal static void RememberDeadlyFall()
        {
            s_DeadlyFallTime = Time.unscaledTime;
        }

        internal static bool SurviveDeath(Condition condition, string overrideCauseOfDeath)
        {
            bool excluded = !string.IsNullOrEmpty(overrideCauseOfDeath) || condition.m_CurrentHP > 0f || Time.unscaledTime - s_DeadlyFallTime < DeadlyFallMemory;
            if (excluded || !IsActive(Find(UniqueId.NotToday))) return false;

            bool sameStruggle = s_SurvivedStruggle && Time.unscaledTime - s_LastStruggleTime < StruggleGrace;
            if (!sameStruggle)
            {
                if (!TryUse(UniqueId.NotToday, "you barely survived")) return false;

                s_SurvivedStruggle = Time.unscaledTime - s_LastStruggleTime < StruggleGrace;
            }

            condition.m_CurrentHP = condition.m_MaxHP * SurvivalShare;

            Rest rest = GameManager.GetRestComponent();
            if (rest != null && rest.IsSleeping()) rest.EndSleeping(true);

            return true;
        }

        internal static void Update()
        {
            if (Time.unscaledTime - s_LastStruggleTime >= StruggleGrace) s_SurvivedStruggle = false;

            if (!Core.IsScenePlayable()) return;

            PlayerStruggle struggle = GameManager.GetPlayerStruggleComponent();
            if (struggle != null && struggle.InStruggle()) s_LastStruggleTime = Time.unscaledTime;
        }

        internal static string DescribeState(Unique unique)
        {
            if (!IsOwned(unique)) return IsReachable(unique) ? "Available" : "Locked";
            if (unique.RechargeHours <= 0f) return "Active";
            if (HoursLeft(unique) > 0.0) return $"Ready in {DescribeHours(HoursLeft(unique))}";

            return NeedsOffering(unique) ? "Needs an offering" : "Ready";
        }

        private static string DescribeHours(double hours)
        {
            int count = Math.Max(1, (int)(hours >= 48.0 ? hours / 24.0 : hours));
            return Pluralize(count, hours >= 48.0 ? "day" : "hour");
        }
    }

    internal sealed class ScaledValue
    {
        private int? m_Owner;
        private double m_Base;
        private double m_Applied;
        private double m_LastWritten;

        internal double Apply(int owner, double current, float factor)
        {
            if (owner != m_Owner || !IsSame(current, m_Applied))
            {
                bool replaced = owner != m_Owner || IsSame(current, m_Base) || IsSame(current, m_LastWritten);
                m_Base = replaced ? current : m_Base + current - m_Applied;
                m_LastWritten = current;
                m_Owner = owner;
            }

            m_Applied = m_Base * factor;
            return m_Applied;
        }

        private static bool IsSame(double first, double second)
        {
            return Math.Abs(first - second) <= Math.Abs(second) * 1e-6;
        }
    }

    internal class Refund
    {
        private double m_Pending;

        internal float Apply(float current, float drained, float factor, float direction)
        {
            if (drained <= 0f || factor <= 1f) return current;

            m_Pending += drained * (1.0 - 1.0 / factor);

            float refunded = (float)(current + direction * m_Pending);
            m_Pending -= direction * ((double)refunded - current);

            return refunded;
        }
    }
}