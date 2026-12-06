using System.Numerics;
using System.Text.Json.Serialization;
using Dalamud.Bindings.ImGui;
using LMeter.Helpers;
using static LMeter.Localization.Loc;

namespace LMeter.Config
{
    public class BarColorsConfig : IConfigPage
    {
        [JsonIgnore]
        public bool Active { get; set; }

        public string Name => Tr("Colors");

        public IConfigPage GetDefault() => new BarColorsConfig();

        public ConfigColor PLDColor = new(168f / 255f, 210f / 255f, 230f / 255f, 1f);
        public ConfigColor DRKColor = new(209f / 255f, 38f / 255f, 204f / 255f, 1f);
        public ConfigColor WARColor = new(207f / 255f, 38f / 255f, 33f / 255f, 1f);
        public ConfigColor GNBColor = new(121f / 255f, 109f / 255f, 48f / 255f, 1f);
        public ConfigColor GLAColor = new(168f / 255f, 210f / 255f, 230f / 255f, 1f);
        public ConfigColor MRDColor = new(207f / 255f, 38f / 255f, 33f / 255f, 1f);

        public ConfigColor SCHColor = new(134f / 255f, 87f / 255f, 255f / 255f, 1f);
        public ConfigColor WHMColor = new(255f / 255f, 240f / 255f, 220f / 255f, 1f);
        public ConfigColor ASTColor = new(255f / 255f, 231f / 255f, 74f / 255f, 1f);
        public ConfigColor SGEColor = new(144f / 255f, 176f / 255f, 255f / 255f, 1f);
        public ConfigColor CNJColor = new(255f / 255f, 240f / 255f, 220f / 255f, 1f);

        public ConfigColor MNKColor = new(214f / 255f, 156f / 255f, 0f / 255f, 1f);
        public ConfigColor NINColor = new(175f / 255f, 25f / 255f, 100f / 255f, 1f);
        public ConfigColor DRGColor = new(65f / 255f, 100f / 255f, 205f / 255f, 1f);
        public ConfigColor SAMColor = new(228f / 255f, 109f / 255f, 4f / 255f, 1f);
        public ConfigColor RPRColor = new(150f / 255f, 90f / 255f, 144f / 255f, 1f);
        public ConfigColor VPRColor = new(16f / 255f, 130f / 255f, 16f / 255f, 1f);
        public ConfigColor PGLColor = new(214f / 255f, 156f / 255f, 0f / 255f, 1f);
        public ConfigColor ROGColor = new(175f / 255f, 25f / 255f, 100f / 255f, 1f);
        public ConfigColor LNCColor = new(65f / 255f, 100f / 255f, 205f / 255f, 1f);

        public ConfigColor BRDColor = new(145f / 255f, 186f / 255f, 94f / 255f, 1f);
        public ConfigColor MCHColor = new(110f / 255f, 225f / 255f, 214f / 255f, 1f);
        public ConfigColor DNCColor = new(226f / 255f, 176f / 255f, 175f / 255f, 1f);
        public ConfigColor ARCColor = new(145f / 255f, 186f / 255f, 94f / 255f, 1f);

        public ConfigColor BLMColor = new(165f / 255f, 121f / 255f, 214f / 255f, 1f);
        public ConfigColor SMNColor = new(45f / 255f, 155f / 255f, 120f / 255f, 1f);
        public ConfigColor RDMColor = new(232f / 255f, 123f / 255f, 123f / 255f, 1f);
        public ConfigColor PCTColor = new(252f / 255f, 146f / 255f, 225f / 255f, 1f);
        public ConfigColor BLUColor = new(0f / 255f, 185f / 255f, 247f / 255f, 1f);
        public ConfigColor THMColor = new(165f / 255f, 121f / 255f, 214f / 255f, 1f);
        public ConfigColor ACNColor = new(45f / 255f, 155f / 255f, 120f / 255f, 1f);

        public ConfigColor UKNColor = new(218f / 255f, 157f / 255f, 46f / 255f, 1f);

        public ConfigColor GetColor(Job job) =>
            job switch
            {
                Job.GLA => this.GLAColor,
                Job.MRD => this.MRDColor,
                Job.PLD => this.PLDColor,
                Job.WAR => this.WARColor,
                Job.DRK => this.DRKColor,
                Job.GNB => this.GNBColor,

                Job.CNJ => this.CNJColor,
                Job.WHM => this.WHMColor,
                Job.SCH => this.SCHColor,
                Job.AST => this.ASTColor,
                Job.SGE => this.SGEColor,

                Job.PGL => this.PGLColor,
                Job.LNC => this.LNCColor,
                Job.ROG => this.ROGColor,
                Job.MNK => this.MNKColor,
                Job.DRG => this.DRGColor,
                Job.NIN => this.NINColor,
                Job.SAM => this.SAMColor,
                Job.RPR => this.RPRColor,
                Job.VPR => this.VPRColor,

                Job.ARC => this.ARCColor,
                Job.BRD => this.BRDColor,
                Job.MCH => this.MCHColor,
                Job.DNC => this.DNCColor,

                Job.THM => this.THMColor,
                Job.ACN => this.ACNColor,
                Job.BLM => this.BLMColor,
                Job.SMN => this.SMNColor,
                Job.RDM => this.RDMColor,
                Job.PCT => this.PCTColor,
                Job.BLU => this.BLUColor,
                _ => this.UKNColor,
            };

        public void DrawConfig(Vector2 size, float padX, float padY, bool border = true)
        {
            if (ImGui.BeginChild($"##{this.Name}", new Vector2(size.X, size.Y), border))
            {
                DrawHelpers.DrawColorSelector(Tr("PLD"), this.PLDColor);
                DrawHelpers.DrawColorSelector(Tr("WAR"), this.WARColor);
                DrawHelpers.DrawColorSelector(Tr("DRK"), this.DRKColor);
                DrawHelpers.DrawColorSelector(Tr("GNB"), this.GNBColor);

                ImGui.NewLine();
                DrawHelpers.DrawColorSelector(Tr("SCH"), this.SCHColor);
                DrawHelpers.DrawColorSelector(Tr("WHM"), this.WHMColor);
                DrawHelpers.DrawColorSelector(Tr("AST"), this.ASTColor);
                DrawHelpers.DrawColorSelector(Tr("SGE"), this.SGEColor);

                ImGui.NewLine();
                DrawHelpers.DrawColorSelector(Tr("MNK"), this.MNKColor);
                DrawHelpers.DrawColorSelector(Tr("NIN"), this.NINColor);
                DrawHelpers.DrawColorSelector(Tr("DRG"), this.DRGColor);
                DrawHelpers.DrawColorSelector(Tr("SAM"), this.SAMColor);
                DrawHelpers.DrawColorSelector(Tr("RPR"), this.RPRColor);
                DrawHelpers.DrawColorSelector(Tr("VPR"), this.VPRColor);

                ImGui.NewLine();
                DrawHelpers.DrawColorSelector(Tr("BRD"), this.BRDColor);
                DrawHelpers.DrawColorSelector(Tr("MCH"), this.MCHColor);
                DrawHelpers.DrawColorSelector(Tr("DNC"), this.DNCColor);

                ImGui.NewLine();
                DrawHelpers.DrawColorSelector(Tr("BLM"), this.BLMColor);
                DrawHelpers.DrawColorSelector(Tr("SMN"), this.SMNColor);
                DrawHelpers.DrawColorSelector(Tr("RDM"), this.RDMColor);
                DrawHelpers.DrawColorSelector(Tr("PCT"), this.PCTColor);
                DrawHelpers.DrawColorSelector(Tr("BLU"), this.BLUColor);

                ImGui.NewLine();
                DrawHelpers.DrawColorSelector(Tr("GLA"), this.GLAColor);
                DrawHelpers.DrawColorSelector(Tr("MRD"), this.MRDColor);
                DrawHelpers.DrawColorSelector(Tr("CNJ"), this.CNJColor);
                DrawHelpers.DrawColorSelector(Tr("PGL"), this.PGLColor);
                DrawHelpers.DrawColorSelector(Tr("ROG"), this.ROGColor);
                DrawHelpers.DrawColorSelector(Tr("LNC"), this.LNCColor);
                DrawHelpers.DrawColorSelector(Tr("ARC"), this.ARCColor);
                DrawHelpers.DrawColorSelector(Tr("THM"), this.THMColor);
                DrawHelpers.DrawColorSelector(Tr("ACN"), this.ACNColor);

                ImGui.NewLine();
                DrawHelpers.DrawColorSelector(Tr("Limit Break"), this.UKNColor);
            }

            ImGui.EndChild();
        }
    }
}
