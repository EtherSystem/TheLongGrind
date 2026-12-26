namespace TheLongGrind
{
    internal static class TreeTab
    {
        private const string ButtonName = "TheLongGrindTab";
        private const float RequestLifetime = 2f;

        private const string OpenName = "TheLongGrindTabOpen";
        private const string ClosedJournalName = "TheLongGrindClosedJournal";

        private static readonly string[] s_Icons = { "ico_skills_fireStarting", "ico_crafting" };

        private static float s_RequestTime = float.NegativeInfinity;
        private static bool s_LetVanillaHandle;
        private static bool s_WarnedMissingJournal;
        private static MiniTopNavButton? s_OpenTab;
        private static MiniTopNavButton? s_ClosedJournal;

        internal static void Ensure(MiniTopNav nav)
        {
            MiniTopNavButton? existing = Find(nav);
            if (!Core.IsAvailable())
            {
                if (existing != null)
                {
                    nav.m_NavElements.Remove(existing);
                    UnityEngine.Object.Destroy(existing.gameObject);
                }

                return;
            }

            if (existing != null) return;

            MiniTopNavButton? journal = FindJournal(nav);
            if (journal != null)
            {
                Create(nav, journal);
            }
            else if (!s_WarnedMissingJournal)
            {
                s_WarnedMissingJournal = true;
                MelonLogger.Warning($"No journal tab in {nav.gameObject.name}, the grind tab was not added there.");
            }
        }

        private static void Create(MiniTopNav nav, MiniTopNavButton journal)
        {
            MiniTopNavButton button = Clone(journal.m_IsCurrentView ? FindClosedJournal() ?? journal : journal, journal, ButtonName);
            button.SetOwner(nav.m_PanelOwner);
            SetIdentity(button);
            Widgets.SetClick(button.m_UIButton, () => Clicked(button));
            nav.m_NavElements.Add(button);
        }

        private static MiniTopNavButton Clone(MiniTopNavButton look, MiniTopNavButton place, string name)
        {
            GameObject clone = UnityEngine.Object.Instantiate(look.gameObject, place.transform.parent, false);
            clone.name = name;
            clone.transform.localPosition = place.transform.localPosition;

            foreach (NotificationFlag flag in clone.GetComponentsInChildren<NotificationFlag>(true)) flag.gameObject.SetActive(false);

            foreach (UIButtonScale scale in clone.GetComponentsInChildren<UIButtonScale>(true))
            {
                scale.hover = Vector3.one;
                scale.pressed = Vector3.one;
            }

            MiniTopNavButton button = clone.GetComponent<MiniTopNavButton>();
            button.m_IsCurrentView = false;

            return button;
        }

        private static MiniTopNavButton? FindClosedJournal()
        {
            Panel_Inventory inventory = InterfaceManager.GetPanel<Panel_Inventory>();
            return inventory == null || inventory.m_MiniTopNav == null ? null : FindJournal(inventory.m_MiniTopNav);
        }

        private static void SetIdentity(MiniTopNavButton button)
        {
            foreach (UILocalize localize in button.GetComponentsInChildren<UILocalize>(true)) UnityEngine.Object.DestroyImmediate(localize);
            foreach (UILabel label in button.GetComponentsInChildren<UILabel>(true)) label.text = "The Long Grind";

            GameObject? target = button.m_UIButton.tweenTarget;
            UISprite? sprite = target == null ? null : target.GetComponent<UISprite>();
            sprite ??= button.GetComponentInChildren<UISprite>(true);
            if (sprite == null) return;

            foreach (string icon in s_Icons)
            {
                UIAtlas? atlas = Widgets.FindAtlas(icon);
                if (atlas != null)
                {
                    sprite.atlas = atlas;
                    sprite.spriteName = icon;
                    button.m_UIButton.normalSprite = icon;
                    button.m_UIButton.hoverSprite = icon;
                    button.m_UIButton.pressedSprite = icon;
                    button.m_UIButton.disabledSprite = icon;
                    return;
                }
            }
        }

        internal static MiniTopNavButton? Find(MiniTopNav nav)
        {
            return FindElement(nav, button => button.gameObject.name == ButtonName);
        }

        internal static MiniTopNavButton? FindJournal(MiniTopNav nav)
        {
            return FindElement(nav, button => button.gameObject.name != ButtonName && Targets(button));
        }

        private static bool Targets(MiniTopNavButton button)
        {
            Panel_Base? target = button.m_TargetPanel == null ? null : button.m_TargetPanel.Panel;
            return target != null && target.TryCast<Panel_Log>() != null;
        }

        private static MiniTopNavButton? FindElement(MiniTopNav nav, Func<MiniTopNavButton, bool> match)
        {
            Il2CppSystem.Collections.Generic.List<MiniTopNavButton> elements = nav.m_NavElements;
            for (int i = 0; elements != null && i < elements.Count; i++)
            {
                if (elements[i] != null && match(elements[i])) return elements[i];
            }

            return null;
        }

        internal static void Arrange(MiniTopNav nav)
        {
            MiniTopNavButton? button = Find(nav);
            if (button == null) return;

            button.m_IsCurrentView = false;
            Widgets.SetActive(button.gameObject, true);
            button.SetEnabled(true);

            float last = float.NegativeInfinity;
            float previous = float.NegativeInfinity;
            bool overlaps = false;
            float current = button.transform.localPosition.x;
            for (int i = 0; i < nav.m_NavElements.Count; i++)
            {
                MiniTopNavButton other = nav.m_NavElements[i];
                if (other == null || other.gameObject.name == ButtonName || !other.gameObject.activeSelf) continue;

                float x = other.transform.localPosition.x;
                overlaps |= Mathf.Abs(x - current) < 5f;
                if (x > last)
                {
                    previous = last;
                    last = x;
                }
                else if (x > previous)
                {
                    previous = x;
                }
            }

            if (overlaps && !float.IsNegativeInfinity(last))
            {
                float step = float.IsNegativeInfinity(previous) ? Mathf.Max(40f, nav.m_NavElementSize) : last - previous;
                Vector3 position = button.transform.localPosition;
                position.x = last + step;
                button.transform.localPosition = position;
            }

            MiniTopNavButton? journal = FindJournal(nav);
            if (journal != null && journal.m_IsCurrentView) ShowAsOpen(nav, TreeScreen.IsOpen);
        }

        internal static void ShowAsOpen(MiniTopNav nav, bool open)
        {
            MiniTopNavButton? button = Find(nav);
            MiniTopNavButton? journal = FindJournal(nav);
            if (button == null || journal == null) return;

            if (open && (s_OpenTab == null || s_ClosedJournal == null)) CreateStandIns(journal);

            Widgets.SetActive(button.gameObject, !open);
            Widgets.SetActive(journal.gameObject, !open);
            Place(s_OpenTab, button, open);
            Place(s_ClosedJournal, journal, open);
            Highlight(nav, open ? s_OpenTab : journal);
        }

        private static void CreateStandIns(MiniTopNavButton journal)
        {
            s_OpenTab = Clone(journal, journal, OpenName);
            SetIdentity(s_OpenTab);
            s_OpenTab.SetEnabled(false);

            s_ClosedJournal = Clone(FindClosedJournal() ?? journal, journal, ClosedJournalName);
            Widgets.SetClick(s_ClosedJournal.m_UIButton, BackToJournal);
            s_ClosedJournal.SetEnabled(true);
        }

        private static void Place(MiniTopNavButton? standIn, MiniTopNavButton original, bool visible)
        {
            if (standIn == null) return;

            Vector3 position = original.transform.localPosition;
            if (standIn.transform.localPosition != position) standIn.transform.localPosition = position;

            Widgets.SetActive(standIn.gameObject, visible);
        }

        private static void BackToJournal()
        {
            GameAudioManager.PlayGUIButtonClick();
            TreeScreen.Close();
        }

        internal static void Highlight(MiniTopNav nav, MiniTopNavButton? button)
        {
            if (nav.m_HighlightSprite == null || button == null) return;

            Transform highlight = nav.m_HighlightSprite.transform;
            Vector3 position = highlight.position;
            position.x = button.transform.position.x;
            highlight.position = position;
        }

        internal static bool AllowVanillaClick(MiniTopNavButton button)
        {
            if (s_LetVanillaHandle) return true;

            if (button.gameObject.name != ButtonName)
            {
                if (!TreeScreen.IsOpen || !Targets(button)) return true;

                BackToJournal();
                return false;
            }

            if (TreeScreen.IsOpen)
            {
                TreeScreen.GoToFirstTab();
            }
            else
            {
                Clicked(button);
            }

            return false;
        }

        private static void Clicked(MiniTopNavButton button)
        {
            if (TreeScreen.IsOpen || button == null) return;

            Panel_Log? journal = button.m_PanelOwner == null ? null : button.m_PanelOwner.TryCast<Panel_Log>();
            if (journal != null)
            {
                GameAudioManager.PlayGUIButtonClick();
                TreeScreen.Open(journal);
                return;
            }

            s_RequestTime = Time.unscaledTime;
            s_LetVanillaHandle = true;
            try
            {
                button.OnButtonClick();
            }
            finally
            {
                s_LetVanillaHandle = false;
            }
        }

        internal static bool ConsumeRequest()
        {
            bool requested = Time.unscaledTime - s_RequestTime < RequestLifetime;
            s_RequestTime = float.NegativeInfinity;
            return requested;
        }
    }

    internal static class TreeScreen
    {
        private static Panel_Log s_Journal = null!;
        private static TreeView s_View = null!;
        private static UITexture s_Backdrop = null!;
        private static readonly List<HiddenObject> s_Hidden = new();
        private static bool s_Failed;

        internal static bool IsOpen { get; private set; }

        private sealed class HiddenObject
        {
            internal GameObject Target = null!;
            internal bool WasActive;
        }

        internal static void Prepare()
        {
            if (IsOpen || s_Failed || IsBuilt()) return;

            try
            {
                Panel_Log journal = InterfaceManager.GetPanel<Panel_Log>();
                if (journal == null || journal.m_MiniTopNav == null || StatusGauge.FindPrefab() == null || !Widgets.HasEveryIcon()) return;

                Build(journal);
            }
            catch (Exception exception)
            {
                MelonLogger.Warning($"The upgrade tree will be built when its tab is opened: {exception.Message}");
            }
        }

        internal static void Open(Panel_Log journal)
        {
            if (IsOpen || s_Failed || journal.m_MiniTopNav == null) return;

            try
            {
                Show(journal);
            }
            catch (Exception exception)
            {
                s_Failed = true;
                IsOpen = true;
                Close();
                MelonLogger.Error($"Grind tab disabled until the next launch: {exception}");
            }
        }

        private static void Show(Panel_Log journal)
        {
            s_Journal = journal;
            if (!IsBuilt()) Build(journal);

            HideJournal(journal);
            UIRoot? uiRoot = Widgets.FindInParents<UIRoot>(journal.transform);
            if (uiRoot != null) s_Backdrop!.transform.position = uiRoot.transform.position;

            s_Backdrop!.gameObject.SetActive(true);
            s_View!.Open(NavPanelOf(journal));
            IsOpen = true;
            TreeTab.ShowAsOpen(journal.m_MiniTopNav, true);
        }

        internal static void Close()
        {
            if (!IsOpen) return;

            IsOpen = false;
            foreach (HiddenObject hidden in s_Hidden)
            {
                if (hidden.Target != null && hidden.WasActive) hidden.Target.SetActive(true);
            }

            s_Hidden.Clear();

            if (s_View != null && s_View.Root != null) s_View.Root.SetActive(false);
            if (s_Backdrop != null) s_Backdrop.gameObject.SetActive(false);
            if (s_Journal != null) TreeTab.ShowAsOpen(s_Journal.m_MiniTopNav, false);
        }

        internal static void Refresh()
        {
            if (IsOpen) s_View.Refresh();
        }

        internal static void GoToFirstTab()
        {
            Il2CppSystem.Collections.Generic.List<MiniTopNavButton> tabs = s_Journal.m_MiniTopNav.m_ActiveElements;
            if (tabs != null && tabs.Count > 0 && tabs[0] != null) tabs[0].OnButtonClick();
        }

        internal static bool HandleInput(Panel_Log journal)
        {
            if (!IsOpen) return false;

            if (InterfaceManager.ShouldImmediatelyExitOverlay() || InputManager.GetEscapePressed(journal) || InputManager.GetOpenJournalPressed(journal) || InputManager.GetOpenInventoryPressed(journal))
            {
                Close();
                journal.ExitInterface();
            }

            return true;
        }

        internal static void LateUpdate()
        {
            if (!IsOpen) return;

            if (s_Journal == null || !s_Journal.IsEnabled())
            {
                Close();
                return;
            }

            foreach (HiddenObject hidden in s_Hidden)
            {
                if (hidden.Target != null && hidden.Target.activeSelf)
                {
                    hidden.WasActive = true;
                    hidden.Target.SetActive(false);
                }
            }

            TreeTab.ShowAsOpen(s_Journal.m_MiniTopNav, true);
            s_View.Scroll(InputManager.GetAxisScrollWheel(s_Journal));
            s_View.Animate();
        }

        private static void HideJournal(Panel_Log journal)
        {
            s_Hidden.Clear();
            Transform top = journal.transform;
            Transform kept = journal.m_MiniTopNav.transform;
            while (kept != null && kept != top)
            {
                Transform parent = kept.parent;
                for (int i = 0; i < parent.childCount; i++)
                {
                    Transform child = parent.GetChild(i);
                    if (child == kept || child == s_View.Root.transform || child == s_Backdrop.transform || IsBackground(child)) continue;

                    s_Hidden.Add(new HiddenObject { Target = child.gameObject, WasActive = child.gameObject.activeSelf });
                    child.gameObject.SetActive(false);
                }

                kept = parent;
            }
        }

        private static bool IsBackground(Transform child)
        {
            if (child.GetComponentInChildren<UILabel>(true) != null || child.GetComponentInChildren<UIButton>(true) != null) return false;

            foreach (UIWidget widget in child.GetComponentsInChildren<UIWidget>(true))
            {
                if (widget.width >= Widgets.DesignHeight) return true;
            }

            return false;
        }

        private static bool IsBuilt()
        {
            return s_View != null && s_View.Root != null && s_Backdrop != null;
        }

        private static void Build(Panel_Log journal)
        {
            Stopwatch watch = Stopwatch.StartNew();
            if (s_Backdrop == null) BuildBackdrop(journal, journal.m_MiniTopNav);
            s_View = new TreeView(journal, NavPanelOf(journal));

            MelonLogger.Msg($"Upgrade tree built in {watch.ElapsedMilliseconds} ms.");
        }

        private static UIPanel NavPanelOf(Panel_Log journal)
        {
            UIPanel? navPanel = Widgets.FindInParents<UIPanel>(journal.m_MiniTopNav.transform);
            return navPanel == null ? journal.m_Panel : navPanel;
        }

        private static void BuildBackdrop(Panel_Log journal, MiniTopNav nav)
        {
            int depth = 0;
            foreach (UIWidget widget in nav.GetComponentsInChildren<UIWidget>(true))
            {
                depth = Math.Min(depth, widget.depth);
            }

            UIRoot? uiRoot = Widgets.FindInParents<UIRoot>(journal.transform);
            int height = uiRoot == null ? (int)Widgets.DesignHeight : uiRoot.activeHeight;
            int width = height * 4;
            Transform parent = nav.transform.parent;
            s_Backdrop = Widgets.CreateRect(parent, "TheLongGrindBackdrop", 0f, 0f, width, height * 2, new Color(0.02f, 0.025f, 0.03f, 0.8f), depth - 1);
            s_Backdrop.gameObject.SetActive(false);
        }
    }

    internal class TreeView
    {
        private static readonly Vector2 s_ViewCenter = new(-176f, -4f);
        private static readonly Vector2 s_AreaSize = new(1890f, 1600f);

        private const int ViewWidth = 818;
        private const int ViewHeight = 428;
        private const float StartZoom = 0.85f;
        private const float MaxZoom = 1.5f;
        private const float ZoomStep = 1.15f;
        private const float ZoomSpeed = 14f;
        private const float PointsSpeed = 9f;
        private const int NodeSize = 62;
        private const int UniqueSize = 78;

        private static readonly NodeSlot[][] s_CornerSlots =
        {
            new NodeSlot[] { new(245f, 165f, 0f, 50f), new(400f, 165f, 0f, 50f), new(555f, 165f, 0f, 50f) },
            new NodeSlot[] { new(535f, 385f, 0f, 50f), new(690f, 385f, 0f, 50f), new(845f, 385f, 0f, 50f) },
            new NodeSlot[] { new(555f, 275f, 0f, 50f), new(710f, 275f, 0f, 50f), new(865f, 275f, 0f, 50f) },
            new NodeSlot[] { new(400f, 55f, 0f, 50f), new(555f, 55f, 0f, 50f), new(710f, 55f, 0f, 50f) }
        };

        private static readonly NodeSlot[][] s_VerticalSlots =
        {
            new NodeSlot[] { new(0f, 165f, 44f, 0f), new(0f, 330f, 44f, 0f), new(-60f, 470f, -44f, 0f) },
            new NodeSlot[] { new(130f, 250f, 44f, 0f), new(230f, 365f, 44f, 0f), new(325f, 485f, 44f, 0f) },
            new NodeSlot[] { new(110f, 450f, 44f, 0f), new(125f, 580f, 44f, 0f), new(125f, 710f, 44f, 0f) },
            new NodeSlot[] { new(-130f, 250f, -44f, 0f), new(-190f, 385f, -44f, 0f), new(-270f, 545f, -44f, 0f) }
        };

        private static readonly NodeSlot s_CornerUnique = new(865f, 165f, 0f, -58f);
        private static readonly NodeSlot s_VerticalUnique = new(-30f, 710f, -52f, 0f);
        private static readonly NodeSlot s_CampUnique = new(190f, 0f, 52f, 0f);
        private static readonly Vector2 s_CornerTitle = new(690f, 482f);
        private static readonly Vector2 s_VerticalTitle = new(48f, 778f);

        private static TreeItem s_Selected = UpgradeTree.Segments[0];

        internal readonly GameObject Root;

        private readonly Transform m_Parent;
        private readonly Transform m_Tree;
        private readonly UIScrollView m_View;
        private readonly UILabel m_Font;
        private readonly UILabel m_Points;
        private readonly UILabel m_Earned;
        private readonly UILabel m_Grinder;
        private readonly TextButton m_Release;
        private readonly TreeBackdrop m_Backdrop;
        private readonly TreeHub m_Hub;
        private readonly TreeDetails m_Details;
        private readonly List<TreeNode> m_Nodes = new();
        private readonly List<TreeLink> m_Links = new();
        private readonly Dictionary<Branch, UILabel> m_BranchNames = new();
        private readonly float m_MinZoom;

        private float m_Zoom = StartZoom;
        private float m_ZoomTarget = StartZoom;
        private Vector2 m_ZoomPoint;
        private double m_ShownPoints;
        private string m_ShownText = string.Empty;
        private float m_OpenTime;

        internal TreeView(Panel_Log journal, UIPanel navPanel)
        {
            Root = Widgets.CreateRoot("TheLongGrindTree", journal, navPanel);
            Root.SetActive(false);
            m_Parent = Root.transform;
            m_Font = journal.m_PageHeader;
            GameObject buttonPrefab = journal.m_NotesButtonWrite.m_Prefab;

            Widgets.CreateLabel(m_Parent, m_Font, "Title", -577f, 252f, 480, 32, 26, Widgets.Text, UIWidget.Pivot.Left, 5).text = "THE LONG GRIND";
            m_Points = Widgets.CreateLabel(m_Parent, m_Font, "Points", 577f, 256f, 420, 30, 25, Widgets.Text, UIWidget.Pivot.Right, 5);
            m_Earned = Widgets.CreateLabel(m_Parent, m_Font, "Earned", 577f, 233f, 420, 18, 13, Widgets.Text, UIWidget.Pivot.Right, 5);
            m_Grinder = Widgets.CreateLabel(m_Parent, m_Font, "Grinder", -577f, -250f, 640, 20, 15, Widgets.Text, UIWidget.Pivot.Left, 5);
            m_Release = Widgets.CreateButton(m_Parent, buttonPrefab, "Release", 408f, -250f, 220, AskRelease);
            Widgets.CreateTexture(m_Parent, "TitleLine", Art.Stroke, 0f, 216f, 1170, 7, Widgets.Line, 2);
            Widgets.CreateTexture(m_Parent, "FooterLine", Art.Stroke, 0f, -224f, 1170, 7, Widgets.Line, 2);

            m_View = Widgets.CreateScrollView(m_Parent, s_ViewCenter, ViewWidth, ViewHeight);
            m_Tree = Widgets.CreateChild("Content", m_View.transform, Vector3.zero).transform;
            m_MinZoom = Mathf.Min(1f, ViewWidth / s_AreaSize.x, ViewHeight / s_AreaSize.y);
            Widgets.CreateArea(m_Tree, "ContentArea", Vector2.zero, (int)s_AreaSize.x, (int)s_AreaSize.y);
            m_Tree.localScale = Vector3.one * StartZoom;

            m_Backdrop = new TreeBackdrop(m_Parent, m_View.transform, s_ViewCenter);
            m_Hub = new TreeHub(m_Tree);
            for (int branch = 0; branch < UpgradeTree.BranchCount; branch++) BuildBranch((Branch)branch);
            BuildCamp();
            m_Details = new TreeDetails(m_Parent, m_Font, buttonPrefab, Act);
        }

        private void BuildBranch(Branch branch)
        {
            bool vertical = branch is Branch.Wilderness or Branch.Handiwork;
            float sideX = vertical || (int)branch % 2 == 1 ? 1f : -1f;
            float sideY = branch is Branch.Metabolism or Branch.Endurance or Branch.Wilderness ? 1f : -1f;
            Color tint = Widgets.TintOf(branch);

            Vector2 title = Vector2.Scale(vertical ? s_VerticalTitle : s_CornerTitle, new Vector2(sideX, sideY));
            UILabel name = Widgets.CreateLabel(m_Tree, m_Font, "Branch", title.x, title.y, 220, 26, 22, Widgets.Text, UIWidget.Pivot.Center, 102);
            name.text = branch.ToString().ToUpperInvariant();
            m_BranchNames[branch] = name;

            Dictionary<Segment, Vector2> placed = new();
            NodeSlot[][] slots = vertical ? s_VerticalSlots : s_CornerSlots;
            Upgrade[] upgrades = UpgradeTree.All.Where(upgrade => upgrade.Branch == branch).ToArray();
            for (int i = 0; i < upgrades.Length; i++)
            {
                foreach (Segment segment in upgrades[i].Segments)
                {
                    NodeSlot slot = slots[i][segment.Index].Mirror(sideX, sideY);
                    placed[segment] = slot.Position;
                    AddNode(segment, slot, NodeSize);
                }
            }

            foreach (Segment target in placed.Keys)
            {
                Segment? source = UpgradeTree.SourceOf(target);
                Vector2 from = source == null ? Vector2.zero : placed[source];
                float fromRadius = (source == null ? TreeHub.Size : NodeSize) / 2f;
                m_Links.Add(new TreeLink(m_Tree, m_View, from, placed[target], fromRadius, NodeSize / 2f, tint, source, target, () => Select(target.Path)));
            }

            Unique unique = UpgradeTree.UniqueOf(branch);
            NodeSlot uniqueSlot = (vertical ? s_VerticalUnique : s_CornerUnique).Mirror(sideX, sideY);
            AddNode(unique, uniqueSlot, UniqueSize);
            foreach (Upgrade required in UpgradeTree.RequiredBy(unique))
            {
                Segment last = required.Segments[^1];
                m_Links.Add(new TreeLink(m_Tree, m_View, placed[last], uniqueSlot.Position, NodeSize / 2f, UniqueSize / 2f, tint, last, null, null));
            }
        }

        private void BuildCamp()
        {
            m_Links.Add(new TreeLink(m_Tree, m_View, Vector2.zero, s_CampUnique.Position, TreeHub.Size / 2f, UniqueSize / 2f, Widgets.TintOf(Branch.Camp), null, null, null));
            AddNode(UpgradeTree.UniqueOf(Branch.Camp), s_CampUnique, UniqueSize);
        }

        private void AddNode(TreeItem item, NodeSlot slot, int size)
        {
            m_Nodes.Add(new TreeNode(m_Tree, m_View, m_Font, item, slot, size, () => Select(item)));
        }

        internal void Open(UIPanel navPanel)
        {
            Widgets.PlaceAbove(Root.GetComponent<UIPanel>(), navPanel);
            Widgets.PlaceAbove(m_View.GetComponent<UIPanel>(), Root.GetComponent<UIPanel>());
            m_OpenTime = Time.unscaledTime;
            m_ShownPoints = GrindSave.State.Points;
            foreach (TreeNode node in m_Nodes) node.ResetHover();
            foreach (TreeLink link in m_Links) link.ResetHover();

            Widgets.FitToScreen(m_Parent);
            Root.SetActive(true);
            Refresh();
        }

        private void Select(TreeItem item)
        {
            s_Selected = item;
            GameAudioManager.PlayGUIButtonClick();
            Refresh();
        }

        private void Act(int levels)
        {
            if (s_Selected is Segment segment && Economy.IsOpen(segment)) Finish(Economy.Buy(segment, levels) > 0);
            else if (s_Selected is Unique unique && !UniqueUpgrades.NeedsOffering(unique)) Finish(UniqueUpgrades.Buy(unique));
            else if (s_Selected is not Segment) AskOffer(s_Selected);
        }

        private void AskOffer(TreeItem item)
        {
            GrinderBar.Confirm("Offer the requested items?\n\nOffered items are gone for good.", () =>
            {
                bool completed = Altar.Offer(item);
                if (completed && item is SegmentPath path) s_Selected = path.Target;

                Finish(completed, true);
            });
        }

        private void Finish(bool done, bool accepted = false)
        {
            if (done) m_Nodes.Find(node => node.Item == s_Selected)?.Burst();

            if (done || accepted) GameAudioManager.PlayGuiConfirm();
            else GameAudioManager.PlayGUIError();

            Refresh();
        }

        private void AskRelease()
        {
            GrinderBar.Confirm("Release your grinder?\n\nItems inside are untouched.", () =>
            {
                Grinder.Release();
                Refresh();
            });
        }

        internal void Refresh()
        {
            m_Earned.text = $"{Economy.Format(GrindSave.State.TotalEarned)} earned in total";

            bool placed = Grinder.IsPlaced;
            m_Release.Show(placed);
            m_Release.Set("RELEASE GRINDER", true);

            if (placed) m_Grinder.text = $"Grinder: {Grinder.Location}";
            else if (!WorldGrinder.IsFound) m_Grinder.text = "An old grinder is hidden somewhere on Great Bear.";
            else m_Grinder.text = Grinder.CanChoose ? $"Old grinder: {WorldGrinder.Region}. Any container can now become yours." : $"Old grinder: {WorldGrinder.Region}";

            foreach (KeyValuePair<Branch, UILabel> name in m_BranchNames) name.Value.color = Widgets.NameColorOf(name.Key);

            if (s_Selected is SegmentPath path && !Economy.CanOpen(path.Target)) s_Selected = path.Target;

            foreach (TreeLink link in m_Links) link.Refresh(s_Selected);
            foreach (TreeNode node in m_Nodes) node.Refresh(node.Item == s_Selected);

            m_Hub.Refresh();
            m_Details.Refresh(s_Selected);
        }

        internal void Animate()
        {
            float openedFor = Time.unscaledTime - m_OpenTime;

            AnimateZoom();
            AnimatePoints();
            m_Backdrop.Animate();
            m_Hub.Animate(openedFor);
            foreach (TreeNode node in m_Nodes) node.Animate(openedFor);
            foreach (TreeLink link in m_Links) link.Animate();
        }

        private void AnimateZoom()
        {
            if (Mathf.Approximately(m_Zoom, m_ZoomTarget)) return;

            float zoom = Settings.options.Animations ? Mathf.Lerp(m_Zoom, m_ZoomTarget, Time.unscaledDeltaTime * ZoomSpeed) : m_ZoomTarget;
            SetZoom(Mathf.Abs(zoom - m_ZoomTarget) < 0.001f ? m_ZoomTarget : zoom);
        }

        private void AnimatePoints()
        {
            double points = GrindSave.State.Points;
            m_ShownPoints += (points - m_ShownPoints) * Mathf.Clamp01(Time.unscaledDeltaTime * PointsSpeed);
            if (!Settings.options.Animations || Math.Abs(points - m_ShownPoints) < 0.5) m_ShownPoints = points;

            string text = $"{Economy.Format(m_ShownPoints)} points";
            if (text == m_ShownText) return;

            m_ShownText = text;
            m_Points.text = text;
        }

        internal void Scroll(float wheel)
        {
            GameObject hovered = UICamera.hoveredObject;
            if (Mathf.Approximately(wheel, 0f) || hovered == null || hovered.GetComponent<UIDragScrollView>() == null) return;

            m_ZoomTarget = Mathf.Clamp(m_ZoomTarget * (wheel > 0f ? ZoomStep : 1f / ZoomStep), m_MinZoom, MaxZoom);
            m_ZoomPoint = (Vector2)m_Parent.InverseTransformPoint(UICamera.lastWorldPosition);
        }

        private void SetZoom(float zoom)
        {
            Vector2 fromPoint = (Vector2)m_View.transform.localPosition - m_ZoomPoint;
            Vector2 move = fromPoint * (zoom / m_Zoom - 1f);
            if (zoom < m_Zoom) move = CenterWhatFits(move, zoom);

            m_Zoom = zoom;
            m_Tree.localScale = Vector3.one * zoom;

            m_View.DisableSpring();
            m_View.currentMomentum = Vector3.zero;
            m_View.MoveRelative(move);
            m_View.InvalidateBounds();
            m_View.RestrictWithinBounds(true);
        }

        private Vector2 CenterWhatFits(Vector2 move, float zoom)
        {
            Vector2 centered = s_ViewCenter - (Vector2)m_View.transform.localPosition;
            if (s_AreaSize.x * zoom <= ViewWidth) move.x = centered.x;
            if (s_AreaSize.y * zoom <= ViewHeight + 1f) move.y = centered.y;

            return move;
        }
    }

    internal readonly record struct NodeSlot(float X, float Y, float LabelX, float LabelY)
    {
        internal Vector2 Position => new(X, Y);

        internal UIWidget.Pivot Pivot => LabelX > 0f ? UIWidget.Pivot.Left : LabelX < 0f ? UIWidget.Pivot.Right : UIWidget.Pivot.Center;

        internal NodeSlot Mirror(float sideX, float sideY)
        {
            return new NodeSlot(X * sideX, Y * sideY, LabelX * sideX, LabelY * sideY);
        }
    }

    internal class TreeNode
    {
        private const float HoverScale = 1.07f;
        private const float BurstSeconds = 0.6f;
        private const float AppearSeconds = 0.3f;
        private const float IconRatio = 0.56f;

        internal readonly TreeItem Item;

        private readonly Color m_Tint;
        private readonly Transform m_Root;
        private readonly ItemGauge m_Gauge;
        private readonly UITexture m_Orbit;
        private readonly UITexture m_Burst;
        private readonly UpgradeIcon m_Icon;
        private readonly UILabel m_Name;
        private readonly UILabel m_Status;

        private bool m_Hovered;
        private bool m_Selected;
        private float m_Scale = 1f;
        private float m_BurstTime = float.NegativeInfinity;

        internal TreeNode(Transform tree, UIScrollView view, UILabel font, TreeItem item, NodeSlot slot, int size, Action onClick)
        {
            Item = item;
            m_Tint = Widgets.TintOf(item.Branch);

            GameObject node = Widgets.CreateChild(item.Key, tree, slot.Position);
            m_Root = node.transform;

            m_Orbit = Widgets.CreateTexture(m_Root, "Orbit", Art.Orbit, 0f, 0f, size + 14, size + 14, Color.clear, 5);
            m_Gauge = new ItemGauge(m_Root, item is Unique, size, 10);
            m_Icon = Widgets.CreateUpgradeIcon(m_Root, item, Mathf.RoundToInt(size * IconRatio), 100);
            m_Burst = Widgets.CreateTexture(m_Root, "Burst", Art.Ring, 0f, 0f, size, size, Color.clear, 101);

            m_Name = Widgets.CreateLabel(m_Root, font, "Name", slot.LabelX, slot.LabelY + 8f, 132, 18, 15, Widgets.Text, slot.Pivot, 102);
            m_Status = Widgets.CreateLabel(m_Root, font, "Status", slot.LabelX, slot.LabelY - 9f, 132, 16, 12, Widgets.Text, slot.Pivot, 102);

            Widgets.AddClickArea(node, new Vector3(slot.LabelX * 0.35f, slot.LabelY * 0.35f, 0f), new Vector3(size + 36f, size + 36f, 1f), onClick, hovered => m_Hovered = hovered);
            Widgets.MakeDraggable(node, view);
        }

        internal void Refresh(bool selected)
        {
            bool open = Item is Segment segment ? Economy.IsOpen(segment) : Item is Unique unique && UniqueUpgrades.IsOwned(unique);

            m_Selected = selected;

            m_Name.text = Item.Name;
            m_Name.color = open ? Widgets.Text : Widgets.Faint;
            m_Status.text = Describe(open);
            m_Status.color = open ? Widgets.Text : Widgets.Faint;

            m_Gauge.Refresh(Item);
            m_Icon.SetColor(!open ? Widgets.Faint : Widgets.IsStarted(Item) && Settings.options.UsesColoredGauges ? Color.Lerp(Color.white, m_Tint, 0.45f) : Widgets.Text);
        }

        private string Describe(bool open)
        {
            if (Item is Unique unique) return UniqueUpgrades.DescribeState(unique);

            return open && Item is Segment segment ? $"Level {GrindSave.GetLevel(segment)} / {segment.Size}" : "Locked";
        }

        internal void Burst()
        {
            if (Settings.options.Animations) m_BurstTime = Time.unscaledTime;
        }

        internal void ResetHover()
        {
            m_Hovered = false;
            m_Scale = 1f;
        }

        internal void Animate(float openedFor)
        {
            bool animated = Settings.options.Animations;
            float appear = animated ? Mathf.SmoothStep(0f, 1f, openedFor / AppearSeconds) : 1f;
            m_Scale = animated ? Mathf.Lerp(m_Scale, m_Hovered ? HoverScale : 1f, Time.unscaledDeltaTime * 14f) : 1f;
            m_Root.localScale = Vector3.one * m_Scale;

            Widgets.SetColor(m_Orbit, Widgets.Text, m_Selected ? 0.85f * appear : 0f);
            if (m_Selected && animated) m_Orbit.transform.localRotation = Quaternion.Euler(0f, 0f, Time.unscaledTime * -9f);

            float burst = (Time.unscaledTime - m_BurstTime) / BurstSeconds;
            Widgets.SetColor(m_Burst, m_Tint, burst < 1f ? (1f - burst) * 0.9f : 0f);
            if (burst < 1f) m_Burst.transform.localScale = Vector3.one * Mathf.Lerp(1f, 2.1f, 1f - (1f - burst) * (1f - burst));
        }
    }

    internal class StatusGauge
    {
        private const float LockedAlpha = 0.35f;
        private const float RingRatio = 0.435f;
        private const int FrontDepth = 40;

        private static GameObject? s_Prefab;
        private static bool s_Warned;

        private readonly UISprite m_Fill;
        private readonly float m_FillOffset;
        private readonly UIWidget m_Group;

        internal static StatusGauge? Create(Transform parent, int size, int depth)
        {
            GameObject? prefab = FindPrefab();
            if (prefab != null) return new StatusGauge(parent, prefab, size, depth);

            if (!s_Warned) MelonLogger.Warning("The status gauge of the game was not found, upgrades are shown without it.");
            s_Warned = true;

            return null;
        }

        internal static GameObject? FindPrefab()
        {
            if (s_Prefab != null) return s_Prefab;

            foreach (GenericStatusBarSpawner spawner in Resources.FindObjectsOfTypeAll<GenericStatusBarSpawner>())
            {
                if (spawner.m_StatusBarType == StatusBar.StatusBarType.Condition || spawner.m_Prefab == null) continue;

                StatusBar bar = spawner.m_Prefab.GetComponent<StatusBar>();
                if (bar != null && bar.m_FillSprite != null) return s_Prefab = spawner.m_Prefab;
            }

            return null;
        }

        private StatusGauge(Transform parent, GameObject prefab, int size, int depth)
        {
            GameObject holder = Widgets.CreateChild("Gauge", parent, Vector3.zero);
            holder.SetActive(false);
            m_Group = holder.AddComponent<UIWidget>();
            m_Group.depth = depth;
            m_Group.SetDimensions(size, size);

            GameObject root = UnityEngine.Object.Instantiate(prefab, holder.transform, false);
            root.transform.localPosition = Vector3.zero;
            root.transform.localScale = Vector3.one;
            NGUITools.SetLayer(root, holder.layer);

            StatusBar bar = root.GetComponent<StatusBar>();
            m_Fill = bar.m_FillSprite;
            m_FillOffset = bar.m_FillSpriteOffset;

            KeepOnlyTheGauge(bar);
            SortDepths(root, depth);

            Bounds bounds = Widgets.Measure(holder.transform, m_Fill);
            float scale = size / Mathf.Max(1f, bounds.size.x * RingRatio);
            Transform front = Widgets.CreateChild("Front", holder.transform, Vector3.zero).transform;
            while (m_Fill.transform.childCount > 0) m_Fill.transform.GetChild(0).SetParent(root.transform, true);
            m_Fill.transform.SetParent(front, true);
            m_Fill.ParentHasChanged();
            m_Fill.gameObject.SetActive(true);
            m_Fill.depth = depth + FrontDepth;

            foreach (Transform part in new[] { root.transform, front })
            {
                part.localScale = Vector3.one * scale;
                part.localPosition = -bounds.center * scale;
            }

            root.SetActive(true);
            holder.SetActive(true);
        }

        private void KeepOnlyTheGauge(StatusBar bar)
        {
            foreach (GameObject arrow in bar.m_UpArrows) Hide(arrow);
            foreach (GameObject arrow in bar.m_DownArrows) Hide(arrow);

            Hide(bar.m_BuffObject);
            Hide(bar.m_DebuffObject);
            Hide(bar.m_BacksplashDepleted);
            Hide(bar.m_BacksplashCritical);
            Hide(bar.m_BacksplashDebuff);
            Hide(bar.m_BacksplashBuff);
            if (bar.m_BacksplashNormal != null) bar.m_BacksplashNormal.SetActive(true);
            if (bar.m_HierarchyRoot != null) bar.m_HierarchyRoot.SetActive(true);

            foreach (UISprite sprite in new[] { bar.m_OuterBoxSprite, bar.m_SpriteWhenEmpty, bar.m_DebuffFillSprite, bar.m_BuffFillSprite, bar.m_CheatDeathDebuffFillSprite })
            {
                if (sprite != null) sprite.enabled = false;
            }

            foreach (UITweener tweener in bar.GetComponentsInChildren<UITweener>(true)) UnityEngine.Object.DestroyImmediate(tweener);
            foreach (UIPanel panel in bar.GetComponentsInChildren<UIPanel>(true)) UnityEngine.Object.DestroyImmediate(panel);
            UnityEngine.Object.DestroyImmediate(bar);
        }

        private static void Hide(GameObject target)
        {
            if (target != null) target.SetActive(false);
        }

        internal void Show(bool visible)
        {
            Widgets.SetActive(m_Group.gameObject, visible);
        }

        private static void SortDepths(GameObject root, int depth)
        {
            UIWidget[] widgets = root.GetComponentsInChildren<UIWidget>(true);
            List<int> depths = widgets.Select(widget => widget.depth).Distinct().OrderBy(value => value).ToList();

            foreach (UIWidget widget in widgets) widget.depth = depth + depths.IndexOf(widget.depth);
        }

        internal void Refresh(float fill, Color color, bool open)
        {
            m_Fill.fillAmount = fill <= 0f || fill >= 1f ? fill : Mathf.Lerp(m_FillOffset, 1f - m_FillOffset, fill);
            m_Fill.color = color;
            m_Group.alpha = open ? 1f : LockedAlpha;
        }
    }

    internal class UniqueGauge
    {
        private const float LockedAlpha = 0.35f;

        private readonly UITexture m_Disc;
        private readonly UITexture m_Ring;
        private readonly UITexture m_Fill;

        internal UniqueGauge(Transform parent, int size, int depth)
        {
            m_Disc = Widgets.CreateTexture(parent, "UniqueDisc", Art.Disc, 0f, 0f, size, size, Widgets.Panel, depth);
            m_Ring = Widgets.CreateTexture(parent, "UniqueRing", Art.Ring, 0f, 0f, size, size, Widgets.Line, depth + 1);
            m_Fill = Widgets.CreateTexture(parent, "UniqueFill", Art.Ring, 0f, 0f, size, size, Widgets.Text, depth + 2);
            m_Fill.type = UIBasicSprite.Type.Filled;
            m_Fill.fillDirection = UIBasicSprite.FillDirection.Radial360;
            m_Fill.invert = true;
        }

        internal void Refresh(float fill, Color color, bool open)
        {
            m_Fill.fillAmount = fill;
            m_Fill.color = color;
            Widgets.SetColor(m_Ring, Widgets.Line, open ? Widgets.Line.a : Widgets.Line.a * LockedAlpha * 2f);
            Widgets.SetColor(m_Disc, Widgets.Panel, open ? Widgets.Panel.a : LockedAlpha);
        }

        internal void Show(bool visible)
        {
            foreach (UITexture part in new[] { m_Disc, m_Ring, m_Fill }) Widgets.SetActive(part.gameObject, visible);
        }
    }

    internal class ItemGauge
    {
        private readonly StatusGauge? m_Status;
        private readonly UniqueGauge? m_Unique;

        internal ItemGauge(Transform parent, bool unique, int size, int depth)
        {
            if (unique) m_Unique = new UniqueGauge(parent, size, depth);
            else m_Status = StatusGauge.Create(parent, size, depth);
        }

        internal void Refresh(TreeItem item)
        {
            if (item is Segment segment) m_Status?.Refresh(Widgets.FillOf(segment), Widgets.GaugeColorOf(segment), Economy.IsOpen(segment));
            else if (item is Unique unique) m_Unique?.Refresh(UniqueUpgrades.ProgressOf(unique), Widgets.GaugeColorOf(unique), UniqueUpgrades.IsOwned(unique));
            else m_Unique?.Refresh(Altar.ProgressOf(item), Widgets.GaugeColorOf(item), true);
        }

        internal void Show(bool visible)
        {
            m_Status?.Show(visible);
            m_Unique?.Show(visible);
        }
    }

    internal class TreeLink
    {
        private const int Thickness = 13;
        private readonly UITexture m_Lit;
        private readonly Color m_Color;
        private readonly Segment? m_Source;
        private readonly Segment? m_Target;
        private readonly PathLock? m_Lock;

        internal TreeLink(Transform parent, UIScrollView view, Vector2 from, Vector2 to, float fromRadius, float toRadius, Color color, Segment? source, Segment? target, Action? onLock)
        {
            m_Source = source;
            m_Target = target;

            Vector2 direction = (to - from).normalized;
            Vector2 start = from + direction * fromRadius;
            Vector2 end = to - direction * toRadius;
            Vector2 center = (start + end) * 0.5f;
            int length = Mathf.RoundToInt((end - start).magnitude);
            Quaternion rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);

            UITexture dim = Widgets.CreateTexture(parent, "Link", Art.Stroke, center.x, center.y, length, Thickness, Widgets.Line, 2);
            dim.transform.localRotation = rotation;

            m_Color = color;
            m_Lit = Widgets.CreateTexture(parent, "LinkLit", Art.Stroke, center.x, center.y, length, Thickness, color, 3);
            m_Lit.transform.localRotation = rotation;
            m_Lit.type = UIBasicSprite.Type.Filled;
            m_Lit.fillDirection = UIBasicSprite.FillDirection.Horizontal;

            if (source != null && onLock != null) m_Lock = new PathLock(parent, view, center, onLock);
        }

        internal void Refresh(TreeItem selected)
        {
            bool finishing = m_Target == null;
            bool open = m_Target != null && Economy.IsOpen(m_Target);
            float level = m_Source == null ? 0f : GrindSave.GetLevel(m_Source);
            float progress = open || m_Source == null ? 1f : level / (finishing ? m_Source.Size : UpgradeTree.RequiredLevel);

            m_Lit.fillAmount = Mathf.Clamp01(progress);
            m_Lit.color = open || finishing && progress >= 1f ? m_Color : Color.Lerp(Widgets.Muted, m_Color, 0.5f);
            m_Lock?.Refresh(m_Target != null && Economy.CanOpen(m_Target), selected == m_Target?.Path);
        }

        internal void ResetHover()
        {
            m_Lock?.ResetHover();
        }

        internal void Animate()
        {
            m_Lock?.Animate();
        }
    }

    internal class PathLock
    {
        private const int Size = 32;
        private const int IconSize = 18;
        private const int OrbitSize = 46;
        private const float HoverScale = 1.12f;

        private static readonly Color s_Fill = new(0.05f, 0.06f, 0.065f, 1f);
        private static readonly string[] s_Icons = { "ico_locked_small", "ico_locked" };

        private readonly GameObject m_Root;
        private readonly UITexture m_Orbit;

        private bool m_Selected;
        private bool m_Hovered;
        private float m_Scale = 1f;

        internal PathLock(Transform parent, UIScrollView view, Vector2 center, Action onClick)
        {
            m_Root = Widgets.CreateChild("Lock", parent, center);
            Transform root = m_Root.transform;
            Widgets.CreateTexture(root, "Disc", Art.Disc, 0f, 0f, Size, Size, s_Fill, 110);
            Widgets.CreateTexture(root, "Ring", Art.Ring, 0f, 0f, Size, Size, Widgets.Text, 111);
            Widgets.CreateIcon(root, s_Icons, 0f, 0f, IconSize, 112);
            m_Orbit = Widgets.CreateTexture(root, "Orbit", Art.Orbit, 0f, 0f, OrbitSize, OrbitSize, Color.clear, 113);

            Widgets.AddClickArea(m_Root, Vector3.zero, new Vector3(OrbitSize, OrbitSize, 1f), onClick, hovered => m_Hovered = hovered);
            Widgets.MakeDraggable(m_Root, view);
            m_Root.SetActive(false);
        }

        internal void Refresh(bool visible, bool selected)
        {
            m_Selected = selected;
            Widgets.SetActive(m_Root, visible);
            Widgets.SetColor(m_Orbit, Widgets.Text, selected ? 0.85f : 0f);
        }

        internal void ResetHover()
        {
            m_Hovered = false;
            m_Scale = 1f;
        }

        internal void Animate()
        {
            if (!m_Root.activeSelf) return;

            bool animated = Settings.options.Animations;
            m_Scale = animated ? Mathf.Lerp(m_Scale, m_Hovered ? HoverScale : 1f, Time.unscaledDeltaTime * 14f) : 1f;
            m_Root.transform.localScale = Vector3.one * m_Scale;
            if (m_Selected && animated) m_Orbit.transform.localRotation = Quaternion.Euler(0f, 0f, Time.unscaledTime * -9f);
        }
    }

    internal class TreeHub
    {
        internal const int Size = 104;

        private const int EmberCount = 9;

        private static readonly Color s_Fire = new(0.96f, 0.62f, 0.30f, 1f);
        private static readonly Color s_Ash = new(0.72f, 0.74f, 0.75f, 1f);
        private static readonly string[] s_Icons = { "ico_skills_fireStarting", "ico_feed_fire" };

        private readonly UITexture m_Glow;
        private readonly UITexture m_Core;
        private readonly UITexture m_Disc;
        private readonly UITexture m_Ring;
        private readonly UISprite? m_Icon;
        private readonly UITexture[] m_Embers = new UITexture[EmberCount];

        internal TreeHub(Transform tree)
        {
            Transform hub = Widgets.CreateChild("Hub", tree, Vector3.zero).transform;
            m_Glow = Widgets.CreateTexture(hub, "Glow", Art.Glow, 0f, 0f, 430, 430, Color.clear, 4);
            m_Disc = Widgets.CreateTexture(hub, "Disc", Art.Disc, 0f, 0f, Size, Size, Widgets.Panel, 5);
            m_Core = Widgets.CreateTexture(hub, "Core", Art.Glow, 0f, -4f, 128, 128, Color.clear, 6);
            m_Ring = Widgets.CreateTexture(hub, "Ring", Art.Ring, 0f, 0f, Size, Size, Widgets.Text, 7);
            m_Icon = Widgets.CreateIcon(hub, s_Icons, 0f, 0f, 54, 8);

            for (int i = 0; i < EmberCount; i++) m_Embers[i] = Widgets.CreateTexture(hub, "Ember", Art.Glow, 0f, 0f, 9, 9, Color.clear, 9);
        }

        internal void Refresh()
        {
            bool colored = Settings.options.ColoredCampfire;

            m_Disc.color = colored ? new Color(0.11f, 0.075f, 0.05f, 0.96f) : Widgets.Panel;
            m_Ring.color = colored ? Color.Lerp(Widgets.Text, s_Fire, 0.4f) : s_Ash;
            if (m_Icon != null) m_Icon.color = colored ? new Color(1f, 0.9f, 0.78f, 1f) : Widgets.Text;
        }

        internal void Animate(float openedFor)
        {
            bool animated = Settings.options.Animations && Settings.options.AnimatedCampfire;
            Color light = Settings.options.ColoredCampfire ? s_Fire : s_Ash;
            float time = Time.unscaledTime;
            float appear = Settings.options.Animations ? Mathf.Clamp01(openedFor / 0.4f) : 1f;
            float flicker = animated ? 0.75f + 0.25f * Mathf.PerlinNoise(time * 2.3f, 0.5f) + 0.12f * Mathf.PerlinNoise(time * 7.1f, 4.2f) : 0.93f;

            Widgets.SetColor(m_Glow, light, 0.20f * flicker * appear);
            Widgets.SetColor(m_Core, light, 0.42f * flicker * appear);

            for (int i = 0; i < EmberCount; i++)
            {
                Widgets.SetActive(m_Embers[i].gameObject, animated);
                if (!animated) continue;

                float life = Mathf.Repeat(time * (0.16f + i % 4 * 0.03f) + i * 0.37f, 1f);
                float sway = Mathf.Sin(time * 1.3f + i * 2.1f) * 9f * life;
                float spread = (Mathf.Repeat(i * 0.618f, 1f) - 0.5f) * 58f;

                m_Embers[i].transform.localPosition = new Vector3(spread + sway, -12f + life * 118f, 0f);
                Widgets.SetColor(m_Embers[i], light, Mathf.Sin(life * Mathf.PI) * 0.8f * appear);
            }
        }
    }

    internal class TreeBackdrop
    {
        private const string AxeLogo = "TLD_axeLogo";
        private const int Height = 440;
        private const float Angle = -22f;
        private const float Follow = 0.2f;

        private static readonly Color s_Color = new(1f, 1f, 1f, 0.1f);
        private static readonly Vector3 s_AxeOffset = new(51f, -32f, 0f);

        private readonly Transform m_Root;
        private readonly Transform m_View;
        private readonly Vector3 m_Center;

        internal TreeBackdrop(Transform root, Transform view, Vector2 center)
        {
            m_View = view;
            m_Center = center;
            m_Root = Widgets.CreateChild("Backdrop", root, center).transform;

            UIWidget? axe = CreateAxe(m_Root);
            if (axe == null)
            {
                MelonLogger.Warning($"{AxeLogo} was not found, the tree is shown without its background.");
                return;
            }

            axe.transform.localPosition = s_AxeOffset;
            axe.transform.localRotation = Quaternion.Euler(0f, 0f, Angle);
        }

        private static UIWidget? CreateAxe(Transform parent)
        {
            UIAtlas? atlas = Widgets.FindAtlas(AxeLogo);
            if (atlas != null)
            {
                UISpriteData data = atlas.GetSprite(AxeLogo);
                UISprite sprite = Widgets.CreateChild("AxeLogo", parent, Vector3.zero).AddComponent<UISprite>();
                sprite.atlas = atlas;
                sprite.spriteName = AxeLogo;
                sprite.type = UIBasicSprite.Type.Simple;
                sprite.depth = 1;
                sprite.color = s_Color;
                sprite.SetDimensions(Height * data.width / data.height, Height);
                return sprite;
            }

            Texture2D? texture = Resources.FindObjectsOfTypeAll<Texture2D>().FirstOrDefault(image => image.name == AxeLogo);
            return texture == null ? null : Widgets.CreateTexture(parent, "AxeLogo", texture, 0f, 0f, Height * texture.width / texture.height, Height, s_Color, 1);
        }

        internal void Animate()
        {
            m_Root.localPosition = Vector3.Lerp(m_Center, m_View.localPosition, Follow);
        }
    }

    internal class TreeDetails
    {
        private const float X = 408f;
        private const float Left = X - 148f;
        private const float Right = X + 148f;
        private const float BadgeX = Left + 40f;
        private const float BadgeY = 143f;
        private const int BadgeSize = 80;
        private const int BadgeIconSize = 44;
        private const int BarWidth = 296;
        private const int CostSize = 18;
        private const int TextSize = 15;
        private const int MaxOfferings = 6;
        private const float OfferingStep = 14f;

        private readonly Dictionary<string, UpgradeIcon> m_Icons = new();
        private readonly ItemGauge m_BadgeGauge;
        private readonly ItemGauge m_UniqueGauge;
        private readonly UITexture m_BarBack;
        private readonly UITexture m_Bar;
        private readonly UILabel m_Name;
        private readonly UILabel m_Branch;
        private readonly UILabel m_Text;
        private readonly UILabel m_Level;
        private readonly UILabel m_Bonus;
        private readonly UILabel m_Goal;
        private readonly UILabel[] m_Offerings = new UILabel[MaxOfferings];
        private readonly UILabel[] m_Amounts = new UILabel[MaxOfferings];
        private readonly UILabel m_Recharge;
        private readonly UILabel m_Cost;
        private readonly TextButton m_Main;
        private readonly TextButton m_BuyTen;

        internal TreeDetails(Transform root, UILabel font, GameObject buttonPrefab, Action<int> onAct)
        {
            Widgets.CreateTexture(root, "DetailPanel", Art.Panel, X, -3f, 342, 414, Widgets.Panel, 1);

            Transform badge = Widgets.CreateChild("Badge", root, new Vector3(BadgeX, BadgeY, 0f)).transform;
            m_BadgeGauge = new ItemGauge(badge, false, BadgeSize, 10);
            m_UniqueGauge = new ItemGauge(badge, true, BadgeSize, 10);
            foreach (TreeItem item in UpgradeTree.All.Select(upgrade => upgrade.Segments[0]).Concat<TreeItem>(UpgradeTree.Uniques).Append(UpgradeTree.Segments[0].Path))
            {
                m_Icons[IconKeyOf(item)] = Widgets.CreateUpgradeIcon(badge, item, BadgeIconSize, 100);
            }

            m_Name = Widgets.CreateLabel(root, font, "DetailName", Left + 92f, 154f, 204, 28, 21, Widgets.Text, UIWidget.Pivot.Left, 5);
            m_Branch = Widgets.CreateLabel(root, font, "DetailBranch", Left + 92f, 131f, 204, 18, 13, Widgets.Text, UIWidget.Pivot.Left, 5);
            m_Text = Widgets.CreateLabel(root, font, "DetailText", Left, 90f, 296, 60, 15, Widgets.Text, UIWidget.Pivot.TopLeft, 5);

            m_Level = Widgets.CreateLabel(root, font, "DetailLevel", Left, 6f, 130, 22, 18, Widgets.Text, UIWidget.Pivot.Left, 5);
            m_Bonus = Widgets.CreateLabel(root, font, "DetailBonus", Right, 6f, 170, 22, 17, Widgets.Text, UIWidget.Pivot.Right, 5);
            m_BarBack = Widgets.CreateTexture(root, "BarBack", Art.Bar, X, -17f, BarWidth, 12, Widgets.Line, 3);
            m_Bar = Widgets.CreateTexture(root, "Bar", Art.Bar, X, -17f, BarWidth, 12, Widgets.Text, 5);
            m_Bar.type = UIBasicSprite.Type.Filled;
            m_Bar.fillDirection = UIBasicSprite.FillDirection.Horizontal;
            m_Goal = Widgets.CreateLabel(root, font, "DetailGoal", Left, -28f, 296, 34, 13, Widgets.Text, UIWidget.Pivot.TopLeft, 5);

            for (int i = 0; i < MaxOfferings; i++)
            {
                m_Offerings[i] = Widgets.CreateLabel(root, font, "DetailOffering", Left, 16f - i * OfferingStep, 192, 14, 13, Widgets.Text, UIWidget.Pivot.Left, 5);
                m_Amounts[i] = Widgets.CreateLabel(root, font, "DetailAmount", Right, 16f - i * OfferingStep, 100, 14, 13, Widgets.Text, UIWidget.Pivot.Right, 5);
            }

            m_Recharge = Widgets.CreateLabel(root, font, "DetailRecharge", X, -56f, 296, 18, TextSize, Widgets.Text, UIWidget.Pivot.Center, 5);

            m_Cost = Widgets.CreateLabel(root, font, "DetailCost", X, -80f, 296, 24, 18, Widgets.Text, UIWidget.Pivot.Center, 5);
            m_Main = Widgets.CreateButton(root, buttonPrefab, "Main", X, -116f, 260, () => onAct(1));
            m_BuyTen = Widgets.CreateButton(root, buttonPrefab, "BuyTen", X, -164f, 260, () => onAct(10));
        }

        private static string IconKeyOf(TreeItem item)
        {
            return item is Segment segment ? segment.Upgrade.Id.ToString() : item is Unique ? item.Key : item.Icon;
        }

        internal void Refresh(TreeItem item)
        {
            foreach (KeyValuePair<string, UpgradeIcon> icon in m_Icons) Widgets.SetActive(icon.Value.Root, icon.Key == IconKeyOf(item));

            m_BadgeGauge.Show(item is Segment);
            m_UniqueGauge.Show(item is not Segment);
            (item is Segment ? m_BadgeGauge : m_UniqueGauge).Refresh(item);

            m_Name.text = item.Name;
            m_Text.text = item.Description;

            Segment? open = item is Segment segment && Economy.IsOpen(segment) ? segment : null;
            foreach (UIWidget widget in new UIWidget[] { m_Level, m_Bonus, m_BarBack, m_Bar, m_Goal }) Widgets.SetActive(widget.gameObject, open != null);

            m_BuyTen.Show(open != null);
            foreach (UILabel label in m_Offerings.Concat(m_Amounts)) label.text = string.Empty;
            m_Recharge.text = string.Empty;

            if (open != null) RefreshSegment(open);
            else if (item is Segment locked) RefreshLocked(locked);
            else if (item is Unique unique) RefreshUnique(unique);
            else RefreshPath((SegmentPath)item);
        }

        private void RefreshSegment(Segment segment)
        {
            int level = GrindSave.GetLevel(segment);
            bool canBuy = Economy.CanBuy(segment);

            m_Branch.text = $"{segment.Branch.ToString().ToUpperInvariant()}   RANK {segment.Upgrade.Rank + 1}";
            m_Bar.color = Widgets.GaugeColorOf(segment);
            m_Bar.fillAmount = Widgets.FillOf(segment);
            m_Level.text = $"Level {level} / {segment.Size}";
            m_Bonus.text = Economy.DescribeNextBonus(segment);
            m_Goal.text = DescribeGoal(segment, level);
            SetCost(Economy.DescribeNextLevel(segment), canBuy || Economy.IsMaxed(segment));
            m_Main.Show(true);
            m_Main.Set("UPGRADE", canBuy);
            m_BuyTen.Set("UPGRADE UP TO 10 TIMES", canBuy);
        }

        private void RefreshLocked(Segment segment)
        {
            m_Branch.text = $"{segment.Branch.ToString().ToUpperInvariant()}   LOCKED";
            m_Main.Show(false);
            SetCost(Economy.CanOpen(segment) ? "Open its path first" : DescribeRequirement(segment), false, TextSize);
        }

        private void RefreshPath(SegmentPath path)
        {
            m_Branch.text = path.Branch.ToString().ToUpperInvariant();
            RefreshOffering(path, Economy.CanOpen(path.Target), DescribeRequirement(path.Target));
        }

        private static string DescribeRequirement(Segment segment)
        {
            return $"Needs {UpgradeTree.SourceOf(segment)?.Name} level {UpgradeTree.RequiredLevel}";
        }

        private void RefreshUnique(Unique unique)
        {
            bool owned = UniqueUpgrades.IsOwned(unique);
            bool needsOffering = UniqueUpgrades.NeedsOffering(unique);

            m_Branch.text = $"{unique.Branch.ToString().ToUpperInvariant()}   UNIQUE";
            bool recharging = owned && UniqueUpgrades.HoursLeft(unique) > 0.0;
            if (needsOffering)
            {
                if (recharging) m_Recharge.text = UniqueUpgrades.DescribeTimeLeft(unique);

                string needed = string.Join(" and ", UpgradeTree.RequiredBy(unique).Select(upgrade => upgrade.Name));
                RefreshOffering(unique, owned || UniqueUpgrades.IsReachable(unique), $"Finish {needed}");
                return;
            }

            m_Offerings[0].text = owned ? string.Empty : "Offering completed";
            m_Main.Show(!owned);
            m_Main.Set("UNLOCK", UniqueUpgrades.CanBuy(unique));
            SetCost(recharging ? UniqueUpgrades.DescribeTimeLeft(unique) : owned ? UniqueUpgrades.DescribeState(unique) : $"{Economy.Format(Economy.CostOf(unique))} points", owned || UniqueUpgrades.CanBuy(unique));
        }

        private void RefreshOffering(TreeItem item, bool reachable, string requirement)
        {
            List<Gift> gifts = Altar.ListGifts(item);
            double[] given = Altar.GivenTo(item);

            for (int slot = 0; slot < item.Offerings.Length; slot++)
            {
                m_Offerings[slot].text = Altar.NameOf(item.Offerings[slot]);
                m_Amounts[slot].text = Altar.DescribeAmount(item, slot, given[slot], gifts);
            }

            m_Main.Show(true);
            m_Main.Set("OFFER", reachable && (Altar.Free || gifts.Count > 0));

            if (!reachable) SetCost(requirement, false, TextSize);
            else if (Altar.Free) SetCost("Free offering", true, TextSize);
            else if (Grinder.Find() == null) SetCost(Grinder.IsPlaced || WorldGrinder.IsFound ? "No grinder in this area" : string.Empty, false, TextSize);
            else SetCost(gifts.Count > 0 ? "(+) is in your grinder" : "Put the offering in your grinder", gifts.Count > 0, TextSize);
        }

        private void SetCost(string text, bool enabled, int size = CostSize)
        {
            m_Cost.text = text;
            m_Cost.fontSize = size;
            m_Cost.color = enabled ? Widgets.Text : Widgets.Faint;
        }

        private static string DescribeGoal(Segment segment, int level)
        {
            Segment[] closed = UpgradeTree.TargetsOf(segment).Where(target => !Economy.IsOpen(target)).ToArray();
            if (closed.Length > 0 && level < UpgradeTree.RequiredLevel) return $"Level {UpgradeTree.RequiredLevel} opens the way to {string.Join(", ", closed.Select(target => target.Name))}";

            if (closed.Length > 0) return $"Click on a padlock to open the way to {string.Join(", ", closed.Select(target => target.Name))}";

            Unique unique = UpgradeTree.UniqueOf(segment.Branch);
            Upgrade[] required = UpgradeTree.RequiredBy(unique);
            if (UniqueUpgrades.IsOwned(unique) || !required.Contains(segment.Upgrade)) return string.Empty;

            return $"Finish {string.Join(" and ", required.Select(upgrade => upgrade.Name))} to reach {unique.Name}";
        }
    }

    internal static class GrinderBar
    {
        private const float RefreshInterval = 0.2f;

        private static GameObject s_Root = null!;
        private static TextButton s_ConvertOne = null!;
        private static TextButton s_ConvertAll = null!;
        private static TextButton s_Place = null!;
        private static Panel_Container s_Panel = null!;
        private static float s_NextRefresh;
        private static bool s_Failed;

        internal static void Refresh(Panel_Container panel)
        {
            if (s_Failed) return;

            try
            {
                RefreshBar(panel);
            }
            catch (Exception exception)
            {
                s_Failed = true;
                MelonLogger.Error($"Grinder buttons disabled until the next launch: {exception}");
            }
        }

        private static void RefreshBar(Panel_Container panel)
        {
            Container container = panel.m_Container;
            if (container == null || !panel.IsEnabled() || panel.m_EnablePending || !Core.IsAvailable())
            {
                Hide();
                return;
            }

            bool grinder = Grinder.IsGrinder(container);
            bool placeable = !grinder && Grinder.CanBecomeGrinder(container);
            if (!grinder && !placeable)
            {
                Hide();
                return;
            }

            if (grinder) Grinder.Remember(container);

            if (s_Root == null)
            {
                Build(panel);
                s_NextRefresh = 0f;
            }

            if (!s_Root!.activeSelf)
            {
                s_Root.SetActive(true);
                s_NextRefresh = 0f;
            }

            if (Time.unscaledTime < s_NextRefresh) return;

            s_NextRefresh = Time.unscaledTime + RefreshInterval;
            PlaceRoot(panel);
            s_ConvertOne.Show(grinder);
            s_ConvertAll.Show(grinder);
            s_Place.Show(placeable);
            if (grinder) RefreshGrinder(panel, container);
        }

        private static void Hide()
        {
            if (s_Root != null) Widgets.SetActive(s_Root, false);
        }

        private static void RefreshGrinder(Panel_Container panel, Container container)
        {
            GearItem? gearItem = panel.m_SelectedTable == SelectedTableEnum.ContainerTable ? panel.GetCurrentlySelectedItem()?.m_GearItem : null;

            s_ConvertOne.Set("CONVERT", Converter.TryConvert(gearItem, out _));
            s_ConvertAll.Set("CONVERT ALL", !container.IsEmpty());
        }

        private static void Build(Panel_Container panel)
        {
            s_Panel = panel;
            GameObject prefab = FindButtonPrefab(panel);
            s_Root = Widgets.CreateRoot("TheLongGrindGrinder", panel, panel.m_Panel);
            Transform root = s_Root.transform;
            s_ConvertOne = Widgets.CreateButton(root, prefab, "Convert", -92f, -4f, 176, AskConvertSelected);
            s_ConvertAll = Widgets.CreateButton(root, prefab, "ConvertAll", 92f, -4f, 176, AskConvertAll);
            s_Place = Widgets.CreateButton(root, prefab, "Place", 0f, -4f, 220, AskPlace);
            s_Place.Set("USE AS GRINDER", true);
        }

        private static GameObject FindButtonPrefab(Panel_Container panel)
        {
            Panel_Log? journal = InterfaceManager.GetPanel<Panel_Log>();
            if (journal == null) journal = InterfaceManager.LoadPanel<Panel_Log>();

            return journal == null ? panel.m_DropAllButton.m_Prefab : journal.m_NotesButtonWrite.m_Prefab;
        }

        private static void PlaceRoot(Panel_Container panel)
        {
            Transform grid = panel.m_ContainerUIComponent.m_ContainerGridBackground.transform;
            Bounds bounds = NGUIMath.CalculateAbsoluteWidgetBounds(grid);
            Transform root = s_Root.transform;
            root.position = new Vector3(bounds.center.x, bounds.min.y, root.position.z);
            float scale = root.localScale.x;
            root.localPosition += new Vector3(Settings.options.ButtonsOffsetX * scale, (Settings.options.ButtonsOffsetY - 46f) * scale, 0f);
        }

        private static void AskPlace()
        {
            Container container = s_Panel.m_Container;
            string name = string.IsNullOrEmpty(s_Panel.m_ContainerDisplayName) ? "Container" : s_Panel.m_ContainerDisplayName;
            Confirm("Use this container as your grinder?\n\nNothing is converted until you ask for it.", () =>
            {
                if (container != null)
                {
                    Grinder.Place(container, name);
                    s_NextRefresh = 0f;
                }
            });
        }

        private static void AskConvertSelected()
        {
            GearItem? gearItem = s_Panel.m_SelectedTable == SelectedTableEnum.ContainerTable ? s_Panel.GetCurrentlySelectedItem()?.m_GearItem : null;
            if (Converter.TryConvert(gearItem, out Conversion conversion))
            {
                AskConvert(new List<Conversion> { conversion });
            }
            else
            {
                GameAudioManager.PlayGUIError();
            }
        }

        private static void AskConvertAll()
        {
            List<Conversion> conversions = Converter.ListConvertible(s_Panel.m_Container);
            if (conversions.Count == 0)
            {
                GameAudioManager.PlayGUIError();
                return;
            }

            AskConvert(conversions);
        }

        private static void AskConvert(List<Conversion> conversions)
        {
            Container container = s_Panel.m_Container;
            GearItem[] gearItems = conversions.Select(conversion => conversion.Item).ToArray();
            string points = Economy.Format(conversions.Sum(conversion => conversion.Points));
            Confirm($"Convert into {points} points?\n\nConverted items are gone for good.", () =>
            {
                if (container == null) return;

                double earned = Converter.Convert(container, gearItems);
                if (earned > 0.0) GameAudioManager.PlayGuiConfirm();

                s_Panel.UpdateFilteredContainerList();
                int lastIndex = Math.Max(0, s_Panel.m_FilteredContainerList.Count - 1);
                s_Panel.m_ContainerSelectedItemIndex = Math.Min(s_Panel.m_ContainerSelectedItemIndex, lastIndex);
                s_Panel.m_ForceRefreshRequested = true;
                s_NextRefresh = 0f;
            });
        }

        internal static void Confirm(string message, Action onConfirm)
        {
            Panel_Confirmation confirmation = InterfaceManager.GetPanel<Panel_Confirmation>();
            confirmation.ShowConfirmPanel(message, "GAMEPLAY_Confirm", "GAMEPLAY_ButtonBack", (Panel_Confirmation.CallbackDelegate)onConfirm, null);
            confirmation.m_CurrentGroup.m_MessageLabel.text = message;
        }
    }

    internal static class Art
    {
        internal const string Bar = "bar";
        internal const string Disc = "disc";
        internal const string Glow = "glow";
        internal const string Orbit = "orbit";
        internal const string Panel = "panel";
        internal const string Ring = "ring";
        internal const string Stroke = "stroke";

        private static readonly Dictionary<string, Texture2D> s_Textures = new();

        internal static Texture2D Get(string name)
        {
            if (s_Textures.TryGetValue(name, out Texture2D? texture) && texture != null) return texture;

            texture = Load(name);
            s_Textures[name] = texture;

            return texture;
        }

        private static Texture2D Load(string name)
        {
            using Stream stream = typeof(Art).Assembly.GetManifestResourceStream($"TheLongGrind.Assets.{name}.png")!;
            using MemoryStream memory = new();
            stream.CopyTo(memory);

            Texture2D texture = new(2, 2, TextureFormat.RGBA32, true)
            {
                name = $"TheLongGrind_{name}",
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp
            };

            ImageConversion.LoadImage(texture, new Il2CppStructArray<byte>(memory.ToArray()), false);

            return texture;
        }
    }

    internal sealed class TextButton
    {
        internal readonly GameObject Root;
        private readonly UIButton m_Button;
        private readonly UILabel m_Label;

        internal TextButton(GameObject root, UIButton button, UILabel label)
        {
            Root = root;
            m_Button = button;
            m_Label = label;
        }

        internal void Set(string text, bool enabled)
        {
            if (m_Label.text != text) m_Label.text = text;

            if (m_Button.isEnabled != enabled) m_Button.isEnabled = enabled;
        }

        internal void Show(bool visible)
        {
            Widgets.SetActive(Root, visible);
        }
    }

    internal class UpgradeIcon
    {
        internal readonly GameObject Root;

        private readonly UISprite[] m_Sprites;

        internal UpgradeIcon(GameObject root, UISprite[] sprites)
        {
            Root = root;
            m_Sprites = sprites;
        }

        internal void SetColor(Color color)
        {
            foreach (UISprite sprite in m_Sprites) sprite.color = color;
        }
    }

    internal static class Widgets
    {
        internal const float DesignHeight = 720f;

        internal static readonly Color Text = new(0.93f, 0.93f, 0.93f, 1f);
        internal static readonly Color Muted = new(0.62f, 0.64f, 0.65f, 1f);
        internal static readonly Color Faint = new(0.36f, 0.38f, 0.39f, 1f);
        internal static readonly Color Line = new(1f, 1f, 1f, 0.22f);
        internal static readonly Color Panel = new(0.05f, 0.06f, 0.065f, 0.92f);

        private static readonly Color[] s_BranchNameColors =
        {
            new(0.90f, 0.70f, 0.42f),
            new(0.66f, 0.80f, 0.56f),
            new(0.54f, 0.77f, 0.93f),
            new(0.88f, 0.53f, 0.47f),
            new(0.76f, 0.66f, 0.90f),
            new(0.45f, 0.78f, 0.74f)
        };

        private static readonly Color[][] s_BranchColors =
        {
            new Color[] { new(0.78f, 0.70f, 0.58f), new(0.64f, 0.55f, 0.44f), new(0.51f, 0.43f, 0.32f) },
            new Color[] { new(0.67f, 0.78f, 0.58f), new(0.52f, 0.64f, 0.44f), new(0.40f, 0.51f, 0.32f) },
            new Color[] { new(0.58f, 0.70f, 0.78f), new(0.44f, 0.56f, 0.64f), new(0.32f, 0.43f, 0.51f) },
            new Color[] { new(0.78f, 0.61f, 0.58f), new(0.64f, 0.44f, 0.45f), new(0.51f, 0.32f, 0.38f) },
            new Color[] { new(0.67f, 0.58f, 0.78f), new(0.52f, 0.44f, 0.64f), new(0.40f, 0.32f, 0.51f) },
            new Color[] { new(0.58f, 0.78f, 0.76f), new(0.44f, 0.64f, 0.62f), new(0.32f, 0.51f, 0.49f) },
            new Color[] { new(0.84f, 0.68f, 0.50f) }
        };

        private static readonly Dictionary<string, UIAtlas> s_AtlasBySprite = new();
        private static int s_AtlasFrame = -1;

        internal static Color TintOf(Branch branch)
        {
            return s_BranchColors[(int)branch][0];
        }

        internal static Color NameColorOf(Branch branch)
        {
            return Settings.options.ColoredBranchNames ? s_BranchNameColors[(int)branch] : Text;
        }

        internal static Color GaugeColorOf(TreeItem item)
        {
            return Settings.options.UsesColoredGauges ? s_BranchColors[(int)item.Branch][item is Segment segment ? segment.Index : 0] : Text;
        }

        internal static float FillOf(Segment segment)
        {
            return (float)GrindSave.GetLevel(segment) / segment.Size;
        }

        internal static bool IsStarted(TreeItem item)
        {
            return item is not Segment segment || GrindSave.GetLevel(segment) > 0;
        }

        internal static void SetColor(UIWidget widget, Color color, float alpha)
        {
            color.a = alpha;
            if (widget.color != color) widget.color = color;
        }

        internal static GameObject CreateRoot(string name, Panel_Base host, UIPanel below)
        {
            GameObject root = CreateChild(name, host.transform, Vector3.zero);
            UIPanel panel = root.AddComponent<UIPanel>();
            PlaceAbove(panel, below);

            FitToScreen(root.transform);

            return root;
        }

        internal static void PlaceAbove(UIPanel panel, UIPanel below)
        {
            panel.depth = below.depth + 1;
            panel.sortingOrder = below.sortingOrder;
        }

        internal static void FitToScreen(Transform root)
        {
            UIRoot? uiRoot = FindInParents<UIRoot>(root);
            if (uiRoot == null) return;

            root.position = uiRoot.transform.position;
            root.localScale = Vector3.one * (uiRoot.activeHeight / DesignHeight);
        }

        internal static T? FindInParents<T>(Transform transform) where T : Component
        {
            while (transform != null)
            {
                T component = transform.GetComponent<T>();
                if (component != null) return component;

                transform = transform.parent;
            }

            return null;
        }

        internal static GameObject CreateChild(string name, Transform parent, Vector3 position)
        {
            GameObject child = new(name) { layer = parent.gameObject.layer };
            child.transform.SetParent(parent, false);
            child.transform.localPosition = position;
            return child;
        }

        internal static void SetActive(GameObject target, bool active)
        {
            if (target.activeSelf != active) target.SetActive(active);
        }

        internal static UIScrollView CreateScrollView(Transform parent, Vector2 center, int width, int height)
        {
            UIPanel host = parent.GetComponent<UIPanel>();
            GameObject content = CreateChild("Tree", parent, center);

            UIPanel panel = content.AddComponent<UIPanel>();
            PlaceAbove(panel, host);
            panel.clipping = UIDrawCall.Clipping.SoftClip;
            panel.baseClipRegion = new Vector4(0f, 0f, width, height);
            panel.clipSoftness = new Vector2(14f, 14f);

            UIScrollView view = content.AddComponent<UIScrollView>();
            view.scale = Vector3.zero;
            view.movement = UIScrollView.Movement.Unrestricted;
            view.dragEffect = UIScrollView.DragEffect.MomentumAndSpring;
            view.restrictWithinPanel = true;
            view.disableDragIfFits = false;
            view.scrollWheelFactor = 0f;

            GameObject area = CreateArea(parent, "DragArea", center, width, height);
            area.AddComponent<BoxCollider>().size = new Vector3(width, height, 1f);
            MakeDraggable(area, view);

            return view;
        }

        internal static GameObject CreateArea(Transform parent, string name, Vector2 center, int width, int height)
        {
            GameObject area = CreateChild(name, parent, center);
            UIWidget widget = area.AddComponent<UIWidget>();
            widget.depth = 0;
            widget.SetDimensions(width, height);
            return area;
        }

        internal static void MakeDraggable(GameObject target, UIScrollView view)
        {
            target.AddComponent<UIDragScrollView>().scrollView = view;
        }

        internal static UITexture CreateRect(Transform parent, string name, float x, float y, int width, int height, Color color, int depth)
        {
            return CreateTexture(parent, name, Texture2D.whiteTexture, x, y, width, height, color, depth);
        }

        internal static UITexture CreateTexture(Transform parent, string name, string art, float x, float y, int width, int height, Color color, int depth)
        {
            return CreateTexture(parent, name, Art.Get(art), x, y, width, height, color, depth);
        }

        internal static UITexture CreateTexture(Transform parent, string name, Texture texture, float x, float y, int width, int height, Color color, int depth)
        {
            UITexture widget = CreateChild(name, parent, new Vector3(x, y, 0f)).AddComponent<UITexture>();
            widget.mainTexture = texture;
            widget.depth = depth;
            widget.color = color;
            widget.SetDimensions(width, height);
            return widget;
        }

        internal static UISprite? CreateIcon(Transform parent, string[] spriteNames, float x, float y, int size, int depth)
        {
            foreach (string spriteName in spriteNames)
            {
                UIAtlas? atlas = FindAtlas(spriteName);
                if (atlas == null) continue;

                UISprite icon = CreateChild("Icon", parent, new Vector3(x, y, 0f)).AddComponent<UISprite>();
                icon.atlas = atlas;
                icon.spriteName = spriteName;
                icon.type = UIBasicSprite.Type.Simple;
                icon.depth = depth;
                icon.SetDimensions(size, size);
                return icon;
            }

            MelonLogger.Warning($"No icon found among: {string.Join(", ", spriteNames)}");
            return null;
        }

        internal static UpgradeIcon CreateUpgradeIcon(Transform parent, TreeItem item, int size, int depth)
        {
            GameObject root = CreateChild("Icon", parent, Vector3.zero);
            UISprite[] sources = item is Segment segment ? HudSpritesOf(segment.Upgrade.Id) : Array.Empty<UISprite>();
            if (sources.Length > 0) return new UpgradeIcon(root, CopySprites(root.transform, sources, size, depth));

            UISprite? icon = CreateIcon(root.transform, new[] { item.Icon }, 0f, 0f, size, depth);
            return new UpgradeIcon(root, icon == null ? Array.Empty<UISprite>() : new[] { icon });
        }

        private static UISprite[] HudSpritesOf(UpgradeId id)
        {
            Panel_HUD hud = InterfaceManager.GetPanel<Panel_HUD>();
            if (hud == null) return Array.Empty<UISprite>();

            UISprite[] sprites = id switch
            {
                UpgradeId.MaxStamina => new[] { hud.m_Sprite_SprintCenter },
                UpgradeId.Scent when hud.m_ScentIndicator != null => new[] { hud.m_ScentIndicator.m_Sprite_ScentIndicator1, hud.m_ScentIndicator.m_Sprite_ScentIndicator2, hud.m_ScentIndicator.m_Sprite_ScentIndicator3 },
                _ => Array.Empty<UISprite>()
            };

            return sprites.Where(sprite => sprite != null && sprite.atlas != null).ToArray();
        }

        private static UISprite[] CopySprites(Transform parent, UISprite[] sources, int size, int depth)
        {
            Transform space = sources[0].transform.parent;
            Bounds[] places = sources.Select(source => Measure(space, source)).ToArray();
            Bounds all = places[0];
            foreach (Bounds place in places) all.Encapsulate(place);

            float scale = size / Mathf.Max(1f, all.size.x, all.size.y);
            UISprite[] copies = new UISprite[sources.Length];
            for (int i = 0; i < sources.Length; i++)
            {
                copies[i] = CreateChild("Part", parent, (places[i].center - all.center) * scale).AddComponent<UISprite>();
                copies[i].atlas = sources[i].atlas;
                copies[i].spriteName = sources[i].spriteName;
                copies[i].type = UIBasicSprite.Type.Simple;
                copies[i].flip = sources[i].flip;
                copies[i].depth = depth;
                copies[i].SetDimensions(Mathf.RoundToInt(places[i].size.x * scale), Mathf.RoundToInt(places[i].size.y * scale));
            }

            return copies;
        }

        internal static Bounds Measure(Transform space, UIWidget widget)
        {
            Il2CppStructArray<Vector3> corners = widget.worldCorners;
            Bounds bounds = new(space.InverseTransformPoint(corners[0]), Vector3.zero);
            bounds.Encapsulate(space.InverseTransformPoint(corners[2]));

            return bounds;
        }

        internal static bool HasEveryIcon()
        {
            return InterfaceManager.GetPanel<Panel_HUD>() != null && UpgradeTree.Segments.Concat<TreeItem>(UpgradeTree.Uniques).All(item => FindAtlas(item.Icon) != null);
        }

        internal static UIAtlas? FindAtlas(string spriteName)
        {
            if (s_AtlasBySprite.TryGetValue(spriteName, out UIAtlas? known) && known != null) return known;
            if (s_AtlasFrame == Time.frameCount) return null;

            s_AtlasFrame = Time.frameCount;
            s_AtlasBySprite.Clear();

            foreach (UIAtlas atlas in Resources.FindObjectsOfTypeAll<UIAtlas>())
            {
                Il2CppSystem.Collections.Generic.List<UISpriteData> sprites = atlas.spriteList;
                for (int i = 0; sprites != null && i < sprites.Count; i++) s_AtlasBySprite.TryAdd(sprites[i].name ?? string.Empty, atlas);
            }

            return s_AtlasBySprite.TryGetValue(spriteName, out UIAtlas? found) ? found : null;
        }

        internal static UILabel CreateLabel(Transform parent, UILabel font, string name, float x, float y, int width, int height, int size, Color color, UIWidget.Pivot pivot, int depth)
        {
            UILabel label = CreateChild(name, parent, Vector3.zero).AddComponent<UILabel>();
            if (font.bitmapFont != null)
            {
                label.bitmapFont = font.bitmapFont;
            }
            else
            {
                label.trueTypeFont = font.trueTypeFont;
            }

            label.supportEncoding = false;
            label.pivot = pivot;
            label.overflowMethod = UILabel.Overflow.ShrinkContent;
            label.multiLine = height > size * 2;
            label.fontSize = size;
            label.color = color;
            label.depth = depth;
            label.SetDimensions(width, height);
            label.transform.localPosition = new Vector3(x, y, 0f);
            return label;
        }

        internal static TextButton CreateButton(Transform parent, GameObject prefab, string name, float x, float y, int width, Action onClick)
        {
            GameObject root = UnityEngine.Object.Instantiate(prefab, parent, false);
            root.name = name;
            root.transform.localPosition = new Vector3(x, y, 0f);
            root.transform.localScale = Vector3.one;
            NGUITools.SetLayer(root, parent.gameObject.layer);
            root.SetActive(true);

            foreach (UILocalize localize in root.GetComponentsInChildren<UILocalize>(true))
            {
                UnityEngine.Object.DestroyImmediate(localize);
            }

            SetButtonWidth(root, width);

            UIButton button = root.GetComponent<UIButton>();
            SetClick(button, onClick);
            return new TextButton(root, button, root.GetComponentInChildren<UILabel>(true));
        }

        private static void SetButtonWidth(GameObject root, int width)
        {
            Transform background = root.transform.Find("Background");
            UISprite? backgroundSprite = background == null ? null : background.GetComponent<UISprite>();
            BoxCollider collider = root.GetComponent<BoxCollider>();
            int vanillaWidth = backgroundSprite != null ? backgroundSprite.width : collider != null ? Mathf.RoundToInt(collider.size.x) : width;

            foreach (UISprite sprite in root.GetComponentsInChildren<UISprite>(true))
            {
                if (sprite.name.StartsWith("Background")) sprite.width = width;
                else if (sprite.width > sprite.height) sprite.width += width - vanillaWidth;
            }

            if (collider != null) collider.size = new Vector3(width, collider.size.y, collider.size.z);
        }

        internal static void SetClick(UIButton button, Action onClick)
        {
            Il2CppSystem.Collections.Generic.List<EventDelegate> handlers = new();
            handlers.Add(new EventDelegate((EventDelegate.Callback)onClick));
            button.onClick = handlers;
        }

        internal static void AddClickArea(GameObject target, Vector3 center, Vector3 size, Action onClick, Action<bool>? onHover = null)
        {
            BoxCollider collider = target.AddComponent<BoxCollider>();
            collider.center = center;
            collider.size = size;

            UIEventListener listener = UIEventListener.Get(target);
            listener.onClick = (UIEventListener.VoidDelegate)(Action<GameObject>)(_ => onClick());
            if (onHover != null) listener.onHover = (UIEventListener.BoolDelegate)(Action<GameObject, bool>)((_, hovered) => onHover(hovered));
        }
    }
}