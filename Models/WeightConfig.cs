namespace ConfigEditor.Models
{
    /// <summary>
    /// A single product-to-weight-range entry. Maps to //WeightConfig and to
    /// //Default in WeightDatas.xml.
    ///
    /// <see cref="ProductClass"/> is the machine-friendly identifier used by the
    /// downstream scan/inference pipeline — by convention it's the product name
    /// in UPPERCASE with spaces replaced by underscores (e.g.
    /// "Full Cream Milk 500ml" -> "FULL_CREAM_MILK_500ML"). The dialog used to
    /// add/edit rows auto-derives this from the product name but users can
    /// override it manually.
    /// </summary>
    public class WeightConfig
    {
        public string Product      { get; set; } = "";
        public string ProductClass { get; set; } = "";
        public string MinWeight    { get; set; } = "";
        public string MaxWeight    { get; set; } = "";

        /// <summary>
        /// Canonical derivation: UPPERCASE + spaces collapsed to underscores.
        /// Used when the user hasn't manually overridden the class field.
        /// </summary>
        public static string DeriveClassFromName(string? productName)
        {
            if (string.IsNullOrWhiteSpace(productName)) return "";
            return productName.Trim().ToUpperInvariant().Replace(' ', '_');
        }
    }
}
