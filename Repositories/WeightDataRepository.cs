using System.IO;
using System.Xml;
using ConfigEditor.Common;
using ConfigEditor.Models;

namespace ConfigEditor.Repositories
{
    /// <summary>Loads and saves <see cref="WeightDataFile"/> against WeightDatas.xml.</summary>
    public class WeightDataRepository
    {
        public string Path { get; set; }

        public WeightDataRepository(string path) { Path = path; }

        public WeightDataFile Load()
        {
            var data = new WeightDataFile();
            if (!File.Exists(Path)) return data;

            var doc = new XmlDocument();
            doc.Load(Path);

            XmlNode def = doc.SelectSingleNode("//Default");
            if (def != null)
            {
                data.Default.Product      = def.ChildText("Product");
                data.Default.ProductClass = def.ChildText("ProductClass");
                data.Default.MinWeight    = def.ChildText("MinWeight");
                data.Default.MaxWeight    = def.ChildText("MaxWeight");
                // Older XML files may not carry ProductClass — derive it on the fly
                // so the imported row already has a sensible machine-friendly id.
                if (string.IsNullOrWhiteSpace(data.Default.ProductClass))
                    data.Default.ProductClass = WeightConfig.DeriveClassFromName(data.Default.Product);
            }

            XmlNodeList rows = doc.SelectNodes("//Weights/WeightConfig");
            if (rows != null)
            {
                foreach (XmlNode w in rows)
                {
                    var cfg = new WeightConfig
                    {
                        Product      = w.ChildText("Product"),
                        ProductClass = w.ChildText("ProductClass"),
                        MinWeight    = w.ChildText("MinWeight"),
                        MaxWeight    = w.ChildText("MaxWeight"),
                    };
                    if (string.IsNullOrWhiteSpace(cfg.ProductClass))
                        cfg.ProductClass = WeightConfig.DeriveClassFromName(cfg.Product);
                    data.Weights.Add(cfg);
                }
            }

            return data;
        }

        public void Save(WeightDataFile data)
        {
            var doc = new XmlDocument();
            doc.AppendChild(doc.CreateXmlDeclaration("1.0", null, null));
            XmlElement root = doc.CreateElement("WeightConfigCollection");
            doc.AppendChild(root);

            XmlElement defEl = doc.CreateElement("Default");
            XmlExtensions.AppendChild(doc, defEl, "Product",      data.Default.Product);
            XmlExtensions.AppendChild(doc, defEl, "ProductClass", data.Default.ProductClass);
            XmlExtensions.AppendChild(doc, defEl, "MinWeight",    data.Default.MinWeight);
            XmlExtensions.AppendChild(doc, defEl, "MaxWeight",    data.Default.MaxWeight);
            root.AppendChild(defEl);

            XmlElement weightsEl = doc.CreateElement("Weights");
            foreach (var w in data.Weights)
            {
                XmlElement wc = doc.CreateElement("WeightConfig");
                XmlExtensions.AppendChild(doc, wc, "Product",      w.Product);
                XmlExtensions.AppendChild(doc, wc, "ProductClass", w.ProductClass);
                XmlExtensions.AppendChild(doc, wc, "MinWeight",    w.MinWeight);
                XmlExtensions.AppendChild(doc, wc, "MaxWeight",    w.MaxWeight);
                weightsEl.AppendChild(wc);
            }
            root.AppendChild(weightsEl);

            doc.Save(Path);
        }
    }
}
