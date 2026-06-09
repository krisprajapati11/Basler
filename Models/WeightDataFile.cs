using System.Collections.Generic;

namespace ConfigEditor.Models
{
    /// <summary>The full contents of WeightDatas.xml: a default entry plus the per-product list.</summary>
    public class WeightDataFile
    {
        public WeightConfig       Default { get; set; } = new WeightConfig();
        public List<WeightConfig> Weights { get; set; } = new List<WeightConfig>();
    }
}
