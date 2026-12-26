namespace TheLongGrind
{
    internal class TLGSettings : JsonModSettings
    {
        [Section("Progression")]

        [Name("Unlock Day")]
        [Description("Default: 100 - The grind tab and the old grinder stay hidden until this day.")]
        [Slider(0, 500, 51)]
        public int UnlockDay = 100;

        [Name("Cost Increase Per Level")]
        [Description("Default: 5% - How much more each level costs than the previous one.")]
        [Slider(1, 10, 10, NumberFormat = "{0:0}%")]
        public int CostIncrease = 5;

        [Section("Interface")]

        [Name("Show Value In Descriptions")]
        [Description("Default: Yes - Adds the grind value of an item at the end of its description.")]
        public bool ShowValue = true;

        [Name("Gauge Style")]
        [Description("Default: Colored - Vanilla uses a single white ring, like the status gauges of the game. Colored uses the color of the branch, darker with each segment.")]
        [Choice("Vanilla", "Colored")]
        public int GaugeStyle = 1;

        [Name("Colored Branch Names")]
        [Description("Default: No - Shows the name of each branch in its own color instead of white.")]
        public bool ColoredBranchNames = false;

        [Name("Colored Campfire")]
        [Description("Default: Yes - If disabled, the campfire in the middle of the tree is white and gray.")]
        public bool ColoredCampfire = true;

        [Name("Animated Campfire")]
        [Description("Default: Yes - Flickering light and embers of the campfire. Needs Animations.")]
        public bool AnimatedCampfire = true;

        [Name("Animations")]
        [Description("Default: Yes - If disabled, nothing is animated in the upgrade tree, campfire included.")]
        public bool Animations = true;

        [Name("Grinder Buttons X Position")]
        [Description("Default: 0 - Moves the grinder buttons left or right in the container screen.")]
        [Slider(-600, 600, 121)]
        public int ButtonsOffsetX = 0;

        [Name("Grinder Buttons Y Position")]
        [Description("Default: 0 - Moves the grinder buttons up or down in the container screen.")]
        [Slider(-400, 400, 81)]
        public int ButtonsOffsetY = 0;

        internal bool UsesColoredGauges => GaugeStyle == 1;
    }

    internal static class Settings
    {
        internal static TLGSettings options = null!;

        internal static void OnLoad()
        {
            options = new TLGSettings();
            options.AddToModSettings("The Long Grind");
        }
    }
}