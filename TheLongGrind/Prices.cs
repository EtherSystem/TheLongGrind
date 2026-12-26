namespace TheLongGrind
{
    internal enum PriceUnit
    {
        Count,
        Kilogram,
        Litre
    }

    internal enum Rarity
    {
        Renewable,
        Exhaustible,
        Unique
    }

    internal readonly struct PriceEntry
    {
        internal readonly double Price;
        internal readonly PriceUnit Unit;
        internal readonly Rarity Rarity;

        internal PriceEntry(double price, PriceUnit unit, Rarity rarity)
        {
            Price = price;
            Unit = unit;
            Rarity = rarity;
        }
    }

    internal static class PriceTable
    {
        private const string GearPrefix = "GEAR_";
        private const string CloneSuffix = "(Clone)";

        internal static int Count => s_Prices.Count;

        internal static bool TryGet(string gearName, out PriceEntry entry)
        {
            return s_Prices.TryGetValue(Normalize(gearName), out entry);
        }

        internal static string Normalize(string gearName)
        {
            if (string.IsNullOrEmpty(gearName)) return string.Empty;

            int clone = gearName.IndexOf(CloneSuffix, StringComparison.Ordinal);
            string name = (clone >= 0 ? gearName.Substring(0, clone) : gearName).Trim();
            return name.StartsWith(GearPrefix, StringComparison.OrdinalIgnoreCase) ? name.Substring(GearPrefix.Length) : name;
        }

        private static PriceEntry Of(double price, PriceUnit unit = PriceUnit.Count, Rarity rarity = Rarity.Renewable)
        {
            return new PriceEntry(price, unit, rarity);
        }

        private static readonly Dictionary<string, PriceEntry> s_Prices = new(StringComparer.OrdinalIgnoreCase)
        {
            // --------------------------------------------------
            // MEAT AND FISH
            // --------------------------------------------------
            ["RawMeatBear"] = Of(22, PriceUnit.Kilogram),
            ["RawMeatMoose"] = Of(22, PriceUnit.Kilogram),
            ["RawMeatDeer"] = Of(20, PriceUnit.Kilogram),
            ["RawMeatCougar"] = Of(20, PriceUnit.Kilogram),
            ["RawMeatWolf"] = Of(17, PriceUnit.Kilogram),
            ["RawMeatRabbit"] = Of(11, PriceUnit.Kilogram),
            ["RawMeatPtarmigan"] = Of(11, PriceUnit.Kilogram),
            ["RawBurbot"] = Of(11, PriceUnit.Kilogram),
            ["RawCohoSalmon"] = Of(11, PriceUnit.Kilogram),
            ["RawGoldeneye"] = Of(11, PriceUnit.Kilogram),
            ["RawLakeWhiteFish"] = Of(11, PriceUnit.Kilogram),
            ["RawRainbowTrout"] = Of(11, PriceUnit.Kilogram),
            ["RawRedIrishLord"] = Of(11, PriceUnit.Kilogram),
            ["RawRockfish"] = Of(11, PriceUnit.Kilogram),
            ["RawSmallMouthBass"] = Of(11, PriceUnit.Kilogram),
            ["CookedMeatBear"] = Of(19.5, PriceUnit.Kilogram),
            ["CookedMeatMoose"] = Of(19.5, PriceUnit.Kilogram),
            ["CookedMeatDeer"] = Of(18, PriceUnit.Kilogram),
            ["CookedMeatCougar"] = Of(18, PriceUnit.Kilogram),
            ["CookedMeatWolf"] = Of(15, PriceUnit.Kilogram),
            ["CookedMeatRabbit"] = Of(9.5, PriceUnit.Kilogram),
            ["CookedMeatPtarmigan"] = Of(9.5, PriceUnit.Kilogram),
            ["CookedBurbot"] = Of(6.5, PriceUnit.Kilogram),
            ["CookedCohoSalmon"] = Of(6.5, PriceUnit.Kilogram),
            ["CookedGoldeneye"] = Of(6.5, PriceUnit.Kilogram),
            ["CookedLakeWhiteFish"] = Of(6.5, PriceUnit.Kilogram),
            ["CookedRainbowTrout"] = Of(6.5, PriceUnit.Kilogram),
            ["CookedRedIrishLord"] = Of(6.5, PriceUnit.Kilogram),
            ["CookedRockfish"] = Of(6.5, PriceUnit.Kilogram),
            ["CookedSmallMouthBass"] = Of(6.5, PriceUnit.Kilogram),
            ["CuredMeat"] = Of(9.5, PriceUnit.Kilogram),
            ["CuredFish"] = Of(9.5, PriceUnit.Kilogram),
            ["AnimalFat"] = Of(14, PriceUnit.Kilogram),

            // --------------------------------------------------
            // HIDES AND ANIMAL PARTS
            // --------------------------------------------------
            ["MooseHide"] = Of(300),
            ["CougarHide"] = Of(300),
            ["BearHide"] = Of(250),
            ["WolfPelt"] = Of(70),
            ["LeatherHide"] = Of(60),
            ["RabbitPelt"] = Of(25),
            ["Gut"] = Of(15),
            ["MooseHideDried"] = Of(300),
            ["CougarHideDried"] = Of(300),
            ["BearHideDried"] = Of(250),
            ["WolfPeltDried"] = Of(70),
            ["LeatherHideDried"] = Of(60),
            ["RabbitPeltDried"] = Of(25),
            ["GutDried"] = Of(15),
            ["CougarClaw"] = Of(80),
            ["PtarmiganFeathers"] = Of(5),
            ["CrowFeather"] = Of(2),

            // --------------------------------------------------
            // PLANTS
            // --------------------------------------------------
            ["RoseHip"] = Of(6, rarity: Rarity.Exhaustible),
            ["BarkTinder"] = Of(4),
            ["OldMansBeardHarvested"] = Of(5),
            ["Burdock"] = Of(12, rarity: Rarity.Exhaustible),
            ["ReishiMushroom"] = Of(12, rarity: Rarity.Exhaustible),
            ["Acorn"] = Of(6, rarity: Rarity.Exhaustible),
            ["CattailStalk"] = Of(4),
            ["CattailTinder"] = Of(1),
            ["CattailPlant"] = Of(5),
            ["BirchSapling"] = Of(20),
            ["MapleSapling"] = Of(25),
            ["BirchSaplingDried"] = Of(20),
            ["MapleSaplingDried"] = Of(25),
            ["AcornShelled"] = Of(5, rarity: Rarity.Exhaustible),
            ["AcornShelledBig"] = Of(18, rarity: Rarity.Exhaustible),
            ["AcornCooked"] = Of(4.5, rarity: Rarity.Exhaustible),
            ["AcornCookedBig"] = Of(16, rarity: Rarity.Exhaustible),
            ["AcornGrounds"] = Of(14, rarity: Rarity.Exhaustible),
            ["RosehipsPrepared"] = Of(129, rarity: Rarity.Exhaustible),
            ["ReishiPrepared"] = Of(21, rarity: Rarity.Exhaustible),
            ["BirchbarkPrepared"] = Of(7),
            ["BurdockPrepared"] = Of(10.5, rarity: Rarity.Exhaustible),

            // --------------------------------------------------
            // MATERIALS
            // --------------------------------------------------
            ["Stone"] = Of(0.5),
            ["ScrapMetal"] = Of(8),
            ["Cloth"] = Of(8),
            ["LeatherDried"] = Of(15),
            ["CarBattery"] = Of(180, rarity: Rarity.Exhaustible),
            ["Fuse"] = Of(12),
            ["WireBundle"] = Of(12),

            // --------------------------------------------------
            // FUEL AND FIRE
            // --------------------------------------------------
            ["Coal"] = Of(5),
            ["Hardwood"] = Of(6),
            ["Softwood"] = Of(4),
            ["ReclaimedWoodB"] = Of(3),
            ["Stick"] = Of(0.5),
            ["Firelog"] = Of(24, rarity: Rarity.Exhaustible),
            ["Newsprint"] = Of(1),
            ["NewsprintRoll"] = Of(1),
            ["PaperStack"] = Of(1),
            ["CashBundle"] = Of(3, rarity: Rarity.Exhaustible),
            ["BookA"] = Of(2),
            ["BookB"] = Of(2),
            ["BookBopen"] = Of(2),
            ["BookC"] = Of(2),
            ["BookD"] = Of(2),
            ["BookE"] = Of(2),
            ["BookEopen"] = Of(2),
            ["BookF"] = Of(2),
            ["BookFopen"] = Of(2),
            ["BookG"] = Of(2),
            ["BookH"] = Of(2),
            ["BookHopen"] = Of(2),
            ["BookI"] = Of(2),
            ["BookLabE_01"] = Of(2),
            ["BookLabE_02"] = Of(2),
            ["BookLabE_03"] = Of(2),
            ["BookLabE_Open_01"] = Of(2),
            ["BookManual"] = Of(2),
            ["PackMatches"] = Of(1),
            ["WoodMatches"] = Of(1.5),
            ["Firestriker"] = Of(60),
            ["MagnifyingLens"] = Of(100),
            ["FlareA"] = Of(16),
            ["BlueFlare"] = Of(28),
            ["Accelerant"] = Of(20),
            ["AccelerantKerosene"] = Of(20),
            ["AccelerantMedium"] = Of(20),
            ["LampFuel"] = Of(30, PriceUnit.Litre),
            ["LampFuelFull"] = Of(30, PriceUnit.Litre),
            ["JerrycanRusty"] = Of(30, PriceUnit.Litre),

            // --------------------------------------------------
            // FIRST AID
            // --------------------------------------------------
            ["BottleAntibiotics"] = Of(2.4),
            ["BottlePainKillers"] = Of(2.4),
            ["BottleCaffeine"] = Of(6),
            ["BottleVitaminC"] = Of(6),
            ["WaterPurificationTablets"] = Of(1.8),
            ["BottleHydrogenPeroxide"] = Of(14),
            ["EmergencyStim"] = Of(45),
            ["HeatPad"] = Of(30),
            ["HeavyBandage"] = Of(3.6),
            ["OldMansBeardDressing"] = Of(13.5),
            ["RoseHipTea"] = Of(116, rarity: Rarity.Exhaustible),
            ["ReishiTea"] = Of(18.5, rarity: Rarity.Exhaustible),
            ["BirchbarkTea"] = Of(6),
            ["BurdockTea"] = Of(9, rarity: Rarity.Exhaustible),
            ["Canister"] = Of(15),

            // --------------------------------------------------
            // FOUND FOOD
            // --------------------------------------------------
            ["AirlineFoodChick"] = Of(69, rarity: Rarity.Exhaustible),
            ["AirlineFoodVeg"] = Of(63, rarity: Rarity.Exhaustible),
            ["BeefJerky"] = Of(13),
            ["CandyBar"] = Of(9),
            ["CondensedMilk"] = Of(28),
            ["DogFood"] = Of(18.5),
            ["EnergyBar"] = Of(18.5),
            ["GranolaBar"] = Of(11),
            ["KetchupChips"] = Of(11),
            ["MapleSyrup"] = Of(22),
            ["MRE"] = Of(29),
            ["PeanutButter"] = Of(101, rarity: Rarity.Exhaustible),
            ["PinnacleCanPeaches"] = Of(16),
            ["CannedBeans"] = Of(22),
            ["Crackers"] = Of(22),
            ["CannedSardines"] = Of(11),
            ["TomatoSoupCan"] = Of(11),
            ["CannedCorn"] = Of(11),
            ["CannedHam"] = Of(61, rarity: Rarity.Exhaustible),
            ["CannedPineapple"] = Of(11),
            ["Carrot"] = Of(6.5),
            ["Cereal_A"] = Of(26),
            ["DriedApples"] = Of(15),
            ["Pickles"] = Of(24),
            ["Potato"] = Of(9),
            ["PotatoCooked"] = Of(8),
            ["Soda"] = Of(9),
            ["SodaGrape"] = Of(9),
            ["SodaOrange"] = Of(9),
            ["SodaEnergy"] = Of(8),
            ["GreenTeaPackage"] = Of(4),
            ["CoffeeTin"] = Of(4),
            ["GreenTeaCup"] = Of(3.6),
            ["CoffeeCup"] = Of(3.6),
            ["AcornCoffeeCup"] = Of(12.5, rarity: Rarity.Exhaustible),
            ["Flour"] = Of(14.5),
            ["OatsTin"] = Of(14.5),
            ["CookingOil"] = Of(12.5),
            ["Salt"] = Of(0.4, rarity: Rarity.Exhaustible),
            ["SaltBag"] = Of(19.5),

            // --------------------------------------------------
            // COOKED MEALS
            // --------------------------------------------------
            ["Broth"] = Of(2.4),
            ["CookedBannock"] = Of(1.2),
            ["CookedBannockAcorn"] = Of(6.5, rarity: Rarity.Exhaustible),
            ["CookedPancake"] = Of(5),
            ["CookedPancakeAcorn"] = Of(16.5, rarity: Rarity.Exhaustible),
            ["CookedPancakePeach"] = Of(31, rarity: Rarity.Exhaustible),
            ["CookedPiePeach"] = Of(5.5),
            ["CookedPieRoseHip"] = Of(15, rarity: Rarity.Exhaustible),
            ["CookedPiePtarmigan"] = Of(2.4),
            ["CookedPieRabbit"] = Of(2.4),
            ["CookedPieVenison"] = Of(3.8),
            ["CookedPieMeat"] = Of(21),
            ["CookedPieFishermans"] = Of(26),
            ["CookedPieForagers"] = Of(78, rarity: Rarity.Exhaustible),
            ["CookedPiePredator"] = Of(30, rarity: Rarity.Exhaustible),
            ["CookedPorridge"] = Of(1.6),
            ["CookedPorridgeFruit"] = Of(40, rarity: Rarity.Exhaustible),
            ["CookedStewPtarmigan"] = Of(9.5),
            ["CookedStewRabbit"] = Of(9.5),
            ["CookedStewTrout"] = Of(9.5),
            ["CookedStewVenison"] = Of(13.5),
            ["CookedStewMeat"] = Of(42),
            ["CookedStewVegetables"] = Of(80, rarity: Rarity.Exhaustible),
            ["CookedFishcakes"] = Of(5),
            ["CookedBarPemmican"] = Of(22, rarity: Rarity.Exhaustible),
            ["CookedSoupPtarmigan"] = Of(46),
            ["CookedSoupRabbit"] = Of(13.5),
            ["CookedSoupPotato"] = Of(24),

            // --------------------------------------------------
            // CLOTHING, HEAD AND HANDS
            // --------------------------------------------------
            ["Balaclava"] = Of(38),
            ["BaseballCap"] = Of(8),
            ["CottonScarf"] = Of(8),
            ["BasicWoolHat"] = Of(16),
            ["WoolWrapCap"] = Of(81, rarity: Rarity.Exhaustible),
            ["ImprovisedHat"] = Of(14),
            ["BasicWoolScarf"] = Of(18),
            ["WoolWrap"] = Of(28),
            ["RabbitskinHat"] = Of(81),
            ["Toque"] = Of(27),
            ["HatGatorBalaclavaA"] = Of(141, rarity: Rarity.Exhaustible),
            ["HatLeatherAviatorA"] = Of(42),
            ["MinersHelmet"] = Of(10),
            ["CougarWrap"] = Of(297),
            ["WolfSkinHat"] = Of(90),
            ["BasicGloves"] = Of(15),
            ["FleeceMittens"] = Of(10),
            ["Gauntlets"] = Of(45),
            ["ImprovisedMittens"] = Of(28),
            ["RabbitSkinMittens"] = Of(117),
            ["SkiGloves"] = Of(25),
            ["Mittens"] = Of(18),
            ["WorkGloves"] = Of(17),
            ["TacticalGloves"] = Of(1200, rarity: Rarity.Unique),
            ["MittenBrownPattern"] = Of(18),
            ["MittenBurgundyPattern"] = Of(18),
            ["MittenBlueStripe"] = Of(18),

            // --------------------------------------------------
            // CLOTHING, TORSO
            // --------------------------------------------------
            ["BearSkinCoat"] = Of(504),
            ["CowichanSweater"] = Of(52),
            ["DownVest"] = Of(19),
            ["CottonShirt"] = Of(11),
            ["PremiumWinterCoat"] = Of(92),
            ["SweaterChristmasA"] = Of(102, rarity: Rarity.Exhaustible),
            ["FishermanSweater"] = Of(42),
            ["CottonHoodie"] = Of(12),
            ["SkiJacket"] = Of(37),
            ["MackinawJacket"] = Of(50),
            ["QualityWinterCoat"] = Of(76),
            ["MilitaryParka"] = Of(64),
            ["MooseHideCloak"] = Of(324),
            ["HeavyParka"] = Of(57),
            ["PlaidShirt"] = Of(13),
            ["LightParka"] = Of(41),
            ["DownSkiJacket"] = Of(41),
            ["InsulatedVest"] = Of(10),
            ["FleeceSweater"] = Of(15),
            ["TeeShirt"] = Of(8),
            ["HeavyWoolSweater"] = Of(30),
            ["WoolSweater"] = Of(19),
            ["DownParka"] = Of(41),
            ["BasicWinterCoat"] = Of(34),
            ["WolfSkinCape"] = Of(306),
            ["WoolShirt"] = Of(23),
            ["JacketLeatherFlightA"] = Of(80),
            ["JerseyHockeyA"] = Of(34),
            ["MinersJacket"] = Of(156, rarity: Rarity.Exhaustible),
            ["TacticalJacket"] = Of(1500, rarity: Rarity.Unique),
            ["TShirtGBI"] = Of(8),
            ["TShirtCM"] = Of(8),
            ["TShirtSnappy"] = Of(8),

            // --------------------------------------------------
            // CLOTHING, LEGS AND FEET
            // --------------------------------------------------
            ["CargoPants"] = Of(21),
            ["CombatPants"] = Of(34),
            ["DeerSkinPants"] = Of(216),
            ["Jeans"] = Of(12),
            ["InsulatedPants"] = Of(52),
            ["LongUnderwear"] = Of(14),
            ["LongUnderwearWool"] = Of(28),
            ["WorkPants"] = Of(31),
            ["MinersPants"] = Of(93, rarity: Rarity.Exhaustible),
            ["WolfSkinPant"] = Of(292),
            ["ClimbingSocks"] = Of(18),
            ["CottonSocks"] = Of(8),
            ["WoolSocks"] = Of(9),
            ["SockMoose"] = Of(9),
            ["SockPlaid"] = Of(9),
            ["SockDots"] = Of(9),
            ["CombatBoots"] = Of(35),
            ["DeerSkinBoots"] = Of(162),
            ["InsulatedBoots"] = Of(56),
            ["LeatherShoes"] = Of(30),
            ["MuklukBoots"] = Of(50),
            ["BasicShoes"] = Of(30),
            ["SkiBoots"] = Of(70),
            ["BasicBoots"] = Of(27),
            ["WorkBoots"] = Of(31),
            ["MinersBoots"] = Of(55),

            // --------------------------------------------------
            // ACCESSORIES
            // --------------------------------------------------
            ["BallisticVest"] = Of(2000, rarity: Rarity.Unique),
            ["Crampons"] = Of(1200, rarity: Rarity.Unique),
            ["ImprovisedCrampons"] = Of(55),
            ["MooseHideBag"] = Of(297),
            ["EarMuffs"] = Of(18),
            ["RifleScabbardA"] = Of(2000, rarity: Rarity.Unique),
            ["ImprovisedDownInsulation"] = Of(51),
            ["ToolBelt"] = Of(2000, rarity: Rarity.Unique),

            // --------------------------------------------------
            // WEAPONS AND AMMO
            // --------------------------------------------------
            ["Rifle"] = Of(200),
            ["Rifle_Vaughns"] = Of(2000, rarity: Rarity.Unique),
            ["Rifle_Barbs"] = Of(2000, rarity: Rarity.Unique),
            ["Rifle_Curators"] = Of(2500, rarity: Rarity.Unique),
            ["Rifle_Trader"] = Of(240),
            ["Revolver"] = Of(160),
            ["RevolverFancy"] = Of(1600, rarity: Rarity.Unique),
            ["RevolverGreen"] = Of(1600, rarity: Rarity.Unique),
            ["RevolverStubNosed"] = Of(1600, rarity: Rarity.Unique),
            ["FlareGun"] = Of(120),
            ["FlareGunAmmoSingle"] = Of(27),
            ["NoiseMaker"] = Of(12.5),
            ["RifleAmmoSingle"] = Of(12.5),
            ["RifleAmmoBox"] = Of(12.5),
            ["RevolverAmmoSingle"] = Of(8.5),
            ["RevolverAmmoBox"] = Of(8.5),
            ["RifleAmmoCasing"] = Of(7),
            ["RevolverAmmoCasing"] = Of(3),
            ["Bullet"] = Of(5),
            ["ScrapLead"] = Of(30, rarity: Rarity.Exhaustible),
            ["GunpowderCan"] = Of(25),
            ["DustingSulfur"] = Of(13),
            ["StumpRemover"] = Of(15),
            ["Bow"] = Of(49),
            ["Bow_Bushcraft"] = Of(63),
            ["Bow_Manufactured"] = Of(1500, rarity: Rarity.Unique),
            ["Bow_Woodwrights"] = Of(2000, rarity: Rarity.Unique),
            ["Arrow"] = Of(14),
            ["ArrowHardened"] = Of(3),
            ["ArrowManufactured"] = Of(27),
            ["BrokenArrow"] = Of(7.6),
            ["BrokenArrowHardened"] = Of(2),
            ["ArrowHead"] = Of(3.6),
            ["ArrowShaft"] = Of(6),

            // --------------------------------------------------
            // TOOLS
            // --------------------------------------------------
            ["Knife"] = Of(80),
            ["KnifeImprovised"] = Of(28),
            ["SurvivalKnife"] = Of(170, rarity: Rarity.Exhaustible),
            ["CougarClawKnife"] = Of(107),
            ["Hatchet"] = Of(29),
            ["HatchetImprovised"] = Of(43),
            ["Hacksaw"] = Of(29),
            ["Hammer"] = Of(70),
            ["Prybar"] = Of(120, rarity: Rarity.Exhaustible),
            ["HighQualityTools"] = Of(29),
            ["SimpleTools"] = Of(40),
            ["WoodworkingTools"] = Of(120, rarity: Rarity.Exhaustible),
            ["SewingKit"] = Of(29),
            ["SharpeningStone"] = Of(40),
            ["RifleCleaningKit"] = Of(60),
            ["CanOpener"] = Of(45, rarity: Rarity.Exhaustible),
            ["CookingPot"] = Of(90, rarity: Rarity.Exhaustible),
            ["Skillet"] = Of(120, rarity: Rarity.Exhaustible),
            ["RecycledCan"] = Of(1),
            ["InsulatedFlask_A"] = Of(60),
            ["InsulatedFlask_G"] = Of(60),
            ["BedRoll"] = Of(240, rarity: Rarity.Exhaustible),
            ["BedRoll_Down"] = Of(282, rarity: Rarity.Exhaustible),
            ["BearSkinBedRoll"] = Of(567),
            ["Rope"] = Of(120, rarity: Rarity.Exhaustible),
            ["Snare"] = Of(16),
            ["SprayPaintCan"] = Of(15),
            ["Flashlight"] = Of(50),
            ["Flashlight_LongLasting"] = Of(800, rarity: Rarity.Unique),
            ["KeroseneLampB"] = Of(50),
            ["KeroseneLamp_Spelunkers"] = Of(1500, rarity: Rarity.Unique),
            ["HookAndLine"] = Of(8),
            ["Hook"] = Of(2.4),
            ["Line"] = Of(6.5),
            ["FishingLureA"] = Of(7),
            ["FishingLureB"] = Of(11.5),
            ["FishingLureC"] = Of(14, rarity: Rarity.Exhaustible),
            ["FishingLureD"] = Of(19.5),
            ["TipUp"] = Of(21),
            ["Travois"] = Of(171),
            ["Camera"] = Of(180, rarity: Rarity.Exhaustible),
            ["FilmBoxColour"] = Of(4),
            ["FilmBoxBW"] = Of(4),
            ["FilmBoxSepia"] = Of(4),
            ["GoldNugget"] = Of(2000, rarity: Rarity.Unique),

            // --------------------------------------------------
            // SKILL BOOKS
            // --------------------------------------------------
            ["BookMending"] = Of(40),
            ["BookRifleFirearmAdvanced"] = Of(40),
            ["BookCarcassHarvesting"] = Of(120, rarity: Rarity.Exhaustible),
            ["BookRifleFirearm"] = Of(120, rarity: Rarity.Exhaustible),
            ["BookGunsmithing"] = Of(40),
            ["BookRevolverFirearm"] = Of(40),
            ["BookArchery"] = Of(40),
            ["BookFireStarting"] = Of(40),
            ["BookIceFishing"] = Of(40),
            ["BookCooking"] = Of(40),
        };
    }
}