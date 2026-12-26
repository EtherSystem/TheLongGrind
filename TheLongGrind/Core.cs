[assembly: MelonInfo(typeof(TheLongGrind.Core), "TheLongGrind", "1.0.0", "EtherSystem", null)]
[assembly: MelonGame("Hinterland", "TheLongDark")]
[assembly: MelonAdditionalDependencies("ModSettings", "ModData")]

namespace TheLongGrind
{
    public class Core : MelonMod
    {
        public override void OnInitializeMelon()
        {
            Settings.OnLoad();
        }

        public override void OnSceneWasInitialized(int buildIndex, string sceneName)
        {
            Bonuses.Invalidate();
            WorldGrinder.ForgetFailure();

            if (IsPlayable(sceneName)) TreeScreen.Prepare();
            if (!sceneName.StartsWith("MainMenu")) return;

            GrindSave.Unload();
            Bonuses.Reset();
        }

        public override void OnLateUpdate()
        {
            UniqueUpgrades.Update();
            WorldGrinder.Update();
            TreeScreen.LateUpdate();
            SelfTest.Update();
        }

        internal static bool IsScenePlayable()
        {
            return IsPlayable(GameManager.m_ActiveScene);
        }

        private static bool IsPlayable(string scene)
        {
            return !string.IsNullOrEmpty(scene) && !scene.StartsWith("MainMenu") && scene != "Boot" && scene != "Empty" && !GameManager.IsStoryMode();
        }

        internal static bool IsAvailable()
        {
            if (!IsScenePlayable()) return false;

            TimeOfDay timeOfDay = GameManager.GetTimeOfDayComponent();

            return timeOfDay != null && timeOfDay.GetDayNumber() >= Settings.options.UnlockDay;
        }
    }

    public class UniqueState
    {
        public double? UsedAt { get; set; }
        public bool Spent { get; set; }
    }

    internal class GrinderPlace
    {
        public string Scene { get; set; } = string.Empty;
        public float[] Position { get; set; } = new float[3];
        public float[] Rotation { get; set; } = new float[3];
    }

    public class GrindState
    {
        public double Points { get; set; }
        public double TotalEarned { get; set; }
        public Dictionary<string, int> Levels { get; set; } = new();
        public HashSet<string> OpenPaths { get; set; } = new();
        public Dictionary<string, double[]> Offered { get; set; } = new();
        public Dictionary<string, UniqueState> Uniques { get; set; } = new();
        public string? GrinderGuid { get; set; }
        public string? GrinderScene { get; set; }
        public string? GrinderName { get; set; }
        public string? WorldGrinderScene { get; set; }
        public bool WorldGrinderFound { get; set; }
    }

    internal static class GrindSave
    {
        private static readonly ModDataManager s_DataManager = new("TheLongGrind", false);

        private static GrindState? s_State;

        internal static GrindState State => s_State ??= Load();

        internal static void Unload()
        {
            s_State = null;
        }

        internal static void Save()
        {
            if (s_State != null) s_DataManager.Save(JsonSerializer.Serialize(s_State));
        }

        private static GrindState Load()
        {
            string? data = s_DataManager.Load();
            if (string.IsNullOrEmpty(data)) return new GrindState();

            try
            {
                GrindState state = JsonSerializer.Deserialize<GrindState>(data) ?? new GrindState();
                state.Levels ??= new Dictionary<string, int>();
                state.OpenPaths ??= new HashSet<string>();
                state.Offered ??= new Dictionary<string, double[]>();
                state.Uniques ??= new Dictionary<string, UniqueState>();
                SplitOldLevels(state);

                return state;
            }
            catch (JsonException exception)
            {
                MelonLogger.Error($"Could not read the grind progress of this save: {exception.Message}");

                return new GrindState();
            }
        }

        private static void SplitOldLevels(GrindState state)
        {
            foreach (Upgrade upgrade in UpgradeTree.All)
            {
                if (!state.Levels.Remove(upgrade.Id.ToString(), out int left)) continue;

                foreach (Segment segment in upgrade.Segments)
                {
                    int level = Math.Clamp(left, 0, segment.Size);
                    if (level > 0) state.Levels[segment.Key] = level;

                    left -= level;
                }
            }
        }

        internal static int GetLevel(Segment segment)
        {
            return State.Levels.TryGetValue(segment.Key, out int level) ? Math.Clamp(level, 0, segment.Size) : 0;
        }

        internal static int GetLevel(Upgrade upgrade)
        {
            return upgrade.Segments.Sum(GetLevel);
        }

        internal static void SetLevel(Segment segment, int level)
        {
            State.Levels[segment.Key] = level;
        }
    }

    internal static class Grinder
    {
        private static Container? s_LastOpened;

        internal static bool CanChoose => UniqueUpgrades.IsOwned(UniqueUpgrades.Find(UniqueId.BringItHome));

        internal static bool IsPlaced => CanChoose && !string.IsNullOrEmpty(GrindSave.State.GrinderGuid);

        internal static string? Location
        {
            get
            {
                GrindState state = GrindSave.State;
                string scene = InterfaceManager.GetNameForScene(state.GrinderScene);
                return string.IsNullOrEmpty(scene) ? state.GrinderName : $"{state.GrinderName}, {scene}";
            }
        }

        internal static bool IsGrinder(Container container)
        {
            if (WorldGrinder.Is(container)) return true;

            GrindState state = GrindSave.State;
            return IsPlaced && state.GrinderScene == GameManager.m_ActiveScene && state.GrinderGuid == GuidOf(container);
        }

        internal static void Remember(Container container)
        {
            s_LastOpened = container;
            if (WorldGrinder.Is(container)) GrindSave.State.WorldGrinderFound = true;
        }

        internal static Container? Find()
        {
            if (s_LastOpened != null && IsGrinder(s_LastOpened)) return s_LastOpened;

            GrindState state = GrindSave.State;
            GameObject? owner = IsPlaced && state.GrinderScene == GameManager.m_ActiveScene ? PdidTable.GetGameObject(state.GrinderGuid) : null;
            Container? container = owner == null ? null : owner.GetComponent<Container>();

            return container != null ? container : WorldGrinder.Find();
        }

        internal static bool CanBecomeGrinder(Container container)
        {
            return CanChoose && !IsPlaced && !container.m_IsCorpse && container.GetComponentInParent<TravoisBigCarryItem>() == null && !string.IsNullOrEmpty(GuidOf(container));
        }

        internal static void Place(Container container, string displayName)
        {
            GrindState state = GrindSave.State;
            state.GrinderGuid = GuidOf(container);
            state.GrinderScene = GameManager.m_ActiveScene;
            state.GrinderName = displayName;
        }

        internal static void Release()
        {
            GrindState state = GrindSave.State;
            state.GrinderGuid = null;
            state.GrinderScene = null;
            state.GrinderName = null;
        }

        private static string GuidOf(Container container)
        {
            return ObjectGuid.MaybeGetGuidFromGameObject(container.gameObject);
        }
    }

    internal static class WorldGrinder
    {
        private const string FixedGuid = "c1f7a3de-5b0e-4c6b-9a58-7e1d2f40b6a9";
        internal const string DisplayName = "Old Grinder";
        private const float CapacityKilograms = 100f;
        private const float CheckInterval = 1f;
        private const string Model = "CONTAINER_SteamerTrunk";
        private const string TalesConfig = "DLC01";

        private static readonly string[] s_TalesScenes = { "HubRegion" };

        private static readonly GrinderPlace[] s_Places =
        {
            new() { Scene = "CrashMountainRegion", Position = new[] { 945.156f, 464.031f, 1156.487f }, Rotation = new[] { 345f, 280f, 345f } },
            new() { Scene = "RiverValleyRegion", Position = new[] { 345.958f, 242.183f, 439.854f }, Rotation = new[] { 0f, 310f, 15f } },
            new() { Scene = "CanneryRegion", Position = new[] { -427.829f, 37.740f, -565.025f }, Rotation = new[] { 0f, 135f, 0f } },
            new() { Scene = "HubRegion", Position = new[] { 190.629f, 262.799f, 445.706f }, Rotation = new[] { 0f, 300f, 0f } },
            new() { Scene = "WhalingStationRegion", Position = new[] { 1101.260f, 17.521f, 1284.795f }, Rotation = new[] { 0f, 60f, 345f } }
        };

        private static Container? s_Container;
        private static float s_NextCheck;
        private static bool s_Failed;

        internal static GrinderPlace? Place => FindPlace(GrindSave.State.WorldGrinderScene) ?? Draw(new System.Random(GameManager.m_SceneTransitionData.m_GameRandomSeed));

        internal static bool IsFound => GrindSave.State.WorldGrinderFound;

        internal static string? Region => Place == null ? null : InterfaceManager.GetNameForScene(Place.Scene);

        private static GrinderPlace? FindPlace(string? scene)
        {
            return Array.Find(s_Places, place => place.Scene == scene);
        }

        private static List<string> ListScenes()
        {
            return s_Places.Select(place => place.Scene).Where(scene => !s_TalesScenes.Contains(scene) || HasTales()).ToList();
        }

        private static GrinderPlace? Draw(System.Random random)
        {
            List<string> scenes = ListScenes();
            GrindSave.State.WorldGrinderFound = false;
            GrindSave.State.WorldGrinderScene = scenes.Count == 0 ? null : scenes[random.Next(scenes.Count)];

            return FindPlace(GrindSave.State.WorldGrinderScene);
        }

        private static bool HasTales()
        {
            OptionalContentManager contents = OptionalContentManager.Instance;
            return contents != null && contents.TryFindConfigFromName(TalesConfig, out OptionalContentConfig config) && contents.CanUseContent(config);
        }

        internal static IEnumerable<string> DescribePlaces()
        {
            string? current = Place?.Scene;
            return ListScenes().Select(scene => $"{InterfaceManager.GetNameForScene(scene)}{(scene == current ? " (current)" : string.Empty)}: {JsonSerializer.Serialize(FindPlace(scene))}");
        }

        internal static bool Is(Container container)
        {
            return s_Container != null && container.Pointer == s_Container.Pointer;
        }

        internal static Container? Find()
        {
            return s_Container != null && IsFound ? s_Container : null;
        }

        internal static void Update()
        {
            if (Time.unscaledTime < s_NextCheck) return;

            s_NextCheck = Time.unscaledTime + CheckInterval;
            Ensure();
        }

        internal static void ForgetFailure()
        {
            s_Failed = false;
        }

        internal static void Ensure()
        {
            if (s_Container != null)
            {
                KeepVisible(s_Container);
                return;
            }

            if (!Core.IsScenePlayable() || !Core.IsAvailable() && !IsFound) return;

            GrinderPlace? place = Place;
            if (place != null && place.Scene == UnityEngine.SceneManagement.SceneManager.GetActiveScene().name) Spawn(ToVector(place.Position), Quaternion.Euler(ToVector(place.Rotation)));
        }

        private static void KeepVisible(Container container)
        {
            if (container.gameObject.activeInHierarchy) return;

            container.transform.root.gameObject.SetActive(true);
            container.gameObject.SetActive(true);
        }

        private static void Spawn(Vector3 position, Quaternion rotation)
        {
            if (s_Failed) return;

            GameObject holder = new("TheLongGrindHolder");
            holder.SetActive(false);
            try
            {
                GameObject root = AssetHelper.SafeInstantiateAssetAsync(Model, holder.transform, false, false).WaitForCompletion();
                Container container = root.GetComponentInChildren<Container>(true);
                root.name = "TheLongGrindGrinder";
                KeepOnlyTheContainer(root);
                Prepare(container);

                root.transform.SetParent(null, false);
                root.transform.position = position;
                root.transform.rotation = rotation;
                s_Container = container;
                root.SetActive(true);
            }
            catch (Exception exception)
            {
                s_Failed = true;
                s_Container = null;
                MelonLogger.Error($"The world grinder could not be created: {exception}");
            }
            finally
            {
                UnityEngine.Object.Destroy(holder);
            }
        }

        private static void KeepOnlyTheContainer(GameObject root)
        {
            foreach (DecorationItem decoration in root.GetComponentsInChildren<DecorationItem>(true)) UnityEngine.Object.DestroyImmediate(decoration);
            foreach (Placeable placeable in root.GetComponentsInChildren<Placeable>(true)) UnityEngine.Object.DestroyImmediate(placeable);
            foreach (BreakDown breakDown in root.GetComponentsInChildren<BreakDown>(true)) UnityEngine.Object.DestroyImmediate(breakDown);
        }

        private static void Prepare(Container container)
        {
            container.m_LocalizedDisplayName = new LocalizedString { m_LocalizationID = DisplayName };
            container.m_Capacity = ItemWeight.FromKilograms(CapacityKilograms);
            container.m_SpawnChance = 100f;
            container.m_RolledSpawnChance = true;
            container.m_StartInspected = true;
            container.m_ChanceEmpty = 100f;
            container.m_MinRandomItems = 0;
            container.m_MaxRandomItems = 0;
            container.m_LootTablePrefab = null;
            container.m_LootTableData = null;
            container.m_LootTable = null;
            container.m_DisableSerialization = false;
            ObjectGuid.MaybeAttachObjectGuidAddOrReplace(container.gameObject, FixedGuid);
        }

        private static Vector3 ToVector(float[] values)
        {
            return new Vector3(values[0], values[1], values[2]);
        }
    }

    internal readonly struct Conversion
    {
        internal readonly GearItem Item;
        internal readonly double Points;

        internal Conversion(GearItem item, double points)
        {
            Item = item;
            Points = points;
        }
    }

    internal static class Converter
    {
        internal static bool TryConvert(GearItem? gearItem, out Conversion conversion)
        {
            conversion = default;
            if (gearItem == null || !PriceTable.TryGet(gearItem.name, out PriceEntry entry) || gearItem.IsWornOut() || HasContents(gearItem)) return false;

            double condition = Math.Clamp(gearItem.GetNormalizedCondition(), 0f, 1f);
            double points = entry.Price * QuantityOf(gearItem, entry.Unit) * condition;
            if (double.IsNaN(points) || points <= 0.0) return false;

            conversion = new Conversion(gearItem, points);
            return true;
        }

        internal static double QuantityOf(GearItem gearItem, PriceUnit unit)
        {
            switch (unit)
            {
                case PriceUnit.Kilogram:
                    return Math.Max(0f, gearItem.GetItemWeightKG(true) / ItemWeight.FromKilograms(1f));
                case PriceUnit.Litre:
                    return gearItem.m_LiquidItem == null ? 0.0 : Math.Max(0f, gearItem.m_LiquidItem.m_Liquid / ItemLiquidVolume.FromLiters(1f));
                default:
                    return UnitsOf(gearItem) * FillOf(gearItem);
            }
        }

        internal static int UnitsOf(GearItem gearItem)
        {
            return gearItem.m_StackableItem == null ? 1 : Math.Max(0, gearItem.m_StackableItem.m_Units);
        }

        internal static double FillOf(GearItem gearItem)
        {
            float fill = 1f;
            FoodItem food = gearItem.m_FoodItem;
            if (food != null && food.m_CaloriesTotal > 0f) fill = food.m_CaloriesRemaining / food.m_CaloriesTotal;

            PowderItem powder = gearItem.m_PowderItem;
            if (powder != null && powder.m_WeightLimit.m_Units > 0) fill = powder.m_Weight / powder.m_WeightLimit;

            LiquidItem liquid = gearItem.m_LiquidItem;
            if (liquid != null && liquid.m_LiquidCapacity.m_Units > 0) fill = liquid.m_Liquid / liquid.m_LiquidCapacity;

            return Math.Clamp(fill, 0f, 1f);
        }

        private static bool HasContents(GearItem gearItem)
        {
            return gearItem.m_InsulatedFlask != null && gearItem.m_InsulatedFlask.GetItemCount() > 0;
        }

        internal static List<Conversion> ListConvertible(Container container)
        {
            List<Conversion> conversions = new();

            Il2CppSystem.Collections.Generic.List<GearItem> gearItems = new();
            container.GetItems(gearItems);
            for (int i = 0; i < gearItems.Count; i++)
            {
                if (TryConvert(gearItems[i], out Conversion conversion)) conversions.Add(conversion);
            }

            return conversions;
        }

        internal static double Convert(Container container, IReadOnlyCollection<GearItem> gearItems)
        {
            HashSet<int> wanted = new(gearItems.Where(gearItem => gearItem != null).Select(gearItem => gearItem.GetInstanceID()));
            double earned = 0.0;
            foreach (Conversion conversion in ListConvertible(container))
            {
                if (wanted.Contains(conversion.Item.GetInstanceID()))
                {
                    earned += conversion.Points;
                    container.DestroyGear(conversion.Item);
                }
            }

            if (earned > 0.0) Economy.Earn(earned);

            return earned;
        }
    }

    internal readonly struct Gift
    {
        internal readonly GearItem Item;
        internal readonly int Units;
        internal readonly int Slot;
        internal readonly double Amount;

        internal Gift(GearItem item, int units, int slot, double amount)
        {
            Item = item;
            Units = units;
            Slot = slot;
            Amount = amount;
        }
    }

    internal static class Altar
    {
        private const double FullItem = 0.99;
        private const double Tolerance = 1e-3;

        private static readonly Dictionary<string, string> s_Names = new();
        private static string s_Language = string.Empty;

        internal static bool Free;

        internal static string NameOf(Offering offering)
        {
            if (s_Language != Localization.Language)
            {
                s_Language = Localization.Language;
                s_Names.Clear();
            }

            string item = offering.Items[^1];
            if (!s_Names.TryGetValue(item, out string? name)) s_Names[item] = name = ReadName(item) ?? offering.Name;

            return name;
        }

        private static string? ReadName(string item)
        {
            try
            {
                GameObject prefab = AssetHelper.SafeLoadAssetAsync<GameObject>($"GEAR_{item}", true).WaitForCompletion();
                GearItem? gearItem = prefab == null ? null : prefab.GetComponent<GearItem>();
                string? name = gearItem == null ? null : gearItem.DisplayName;
                return string.IsNullOrEmpty(name) ? null : name;
            }
            catch (Exception exception)
            {
                MelonLogger.Warning($"The name of {item} could not be read: {exception.Message}");
                return null;
            }
        }

        internal static double[] GivenTo(TreeItem target)
        {
            int count = target.Offerings.Length;
            return GrindSave.State.Offered.TryGetValue(target.Key, out double[]? given) && given.Length == count ? given : new double[count];
        }

        internal static float ProgressOf(TreeItem target)
        {
            double[] given = GivenTo(target);
            return given.Length == 0 ? 0f : (float)given.Select((amount, slot) => amount / target.Offerings[slot].Amount).Average();
        }

        internal static List<Gift> ListGifts(TreeItem target)
        {
            List<Gift> gifts = new();
            Container? container = Grinder.Find();
            if (container == null) return gifts;

            Il2CppSystem.Collections.Generic.List<GearItem> found = new();
            container.GetItems(found);

            List<GearItem> gearItems = new();
            for (int i = 0; i < found.Count; i++)
            {
                if (found[i] != null && !found[i].IsWornOut()) gearItems.Add(found[i]);
            }

            gearItems = gearItems.OrderBy(gearItem => gearItem.GetNormalizedCondition()).ToList();

            double[] given = GivenTo(target);
            for (int slot = 0; slot < given.Length; slot++)
            {
                Offering offering = target.Offerings[slot];
                double missing = offering.Amount - given[slot];
                foreach (GearItem gearItem in gearItems.Where(gearItem => Accepts(offering, gearItem)))
                {
                    if (missing <= Tolerance) break;

                    int units = Converter.UnitsOf(gearItem);
                    double perUnit = units == 0 ? 0.0 : offering.Unit == PriceUnit.Count ? 1.0 : Converter.QuantityOf(gearItem, offering.Unit) / units;
                    if (perUnit <= 0.0) continue;

                    int taken = UnitsFor(missing, perUnit, units);
                    gifts.Add(new Gift(gearItem, taken, slot, taken * perUnit));
                    missing -= taken * perUnit;
                }
            }

            return gifts;
        }

        internal static int UnitsFor(double missing, double perUnit, int units)
        {
            return (int)Math.Min(units, Math.Max(1.0, Math.Ceiling((missing - Tolerance) / perUnit)));
        }

        private static bool Accepts(Offering offering, GearItem gearItem)
        {
            string name = PriceTable.Normalize(gearItem.name);
            return offering.Items.Contains(name, StringComparer.OrdinalIgnoreCase) && (offering.Unit != PriceUnit.Count || Converter.FillOf(gearItem) >= FullItem);
        }

        internal static bool Offer(TreeItem target)
        {
            Container? container = Grinder.Find();
            double[] given = GivenTo(target);
            if (!Free)
            {
                if (container == null) return false;

                foreach (Gift gift in ListGifts(target))
                {
                    given[gift.Slot] = Math.Min(target.Offerings[gift.Slot].Amount, given[gift.Slot] + gift.Amount);
                    Take(container, gift);
                }
            }

            GrindSave.State.Offered[target.Key] = given;
            if (!Free && given.Where((amount, slot) => amount < target.Offerings[slot].Amount - Tolerance).Any()) return false;

            GrindSave.State.Offered.Remove(target.Key);
            if (target is Unique unique) UniqueUpgrades.Restore(unique);
            else GrindSave.State.OpenPaths.Add(target.Key);

            return true;
        }

        private static void Take(Container container, Gift gift)
        {
            if (gift.Units >= Converter.UnitsOf(gift.Item)) container.DestroyGear(gift.Item);
            else gift.Item.m_StackableItem.m_Units -= gift.Units;
        }

        internal static string DescribeAmount(TreeItem target, int slot, double given, IEnumerable<Gift> gifts)
        {
            Offering offering = target.Offerings[slot];
            double available = gifts.Where(gift => gift.Slot == slot).Sum(gift => gift.Amount);
            string unit = offering.Unit == PriceUnit.Kilogram ? " kg" : string.Empty;
            string found = available > 0.0 ? $"(+{Economy.Format(available)})  " : string.Empty;

            return $"{found}{Economy.Format(given)} / {Economy.Format(offering.Amount)}{unit}";
        }
    }
}