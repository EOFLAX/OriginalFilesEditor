using System.Collections.Generic;

namespace OriginalFilesEditor
{
    public class TestData
    {
        // numeric parameters
        public float Pmax { get; set; }
        public float PQ { get; set; }
        public float KQ { get; set; }
        public float Ratio { get; set; }
        public float R { get; set; }
        public float Cycles { get; set; }

        // Force series values (in counts)
        public List<float> ForceSeries { get; set; } = new List<float>();

        // Offsets for numeric parameters in .val file
        public int ValPmaxOffset { get; set; }
        public int ValPQOffset { get; set; }
        public int ValKQOffset { get; set; }
        public int ValRatioOffset { get; set; }
        public int ValROffset { get; set; }
        public int ValCyclesOffset { get; set; }

        // Offset for force series in .mvl
        public int MvlForceOffset { get; set; }

        // Extension/elongation series values (in mm) extracted from .cov
        public List<float> ExtensionSeries { get; set; } = new List<float>();

        // Offset for extension series in .cov
        public int CovExtensionOffset { get; set; }

        public string ValFilePath { get; set; }
        public string CovFilePath { get; set; }
        public string MvlFilePath { get; set; }
    }
}