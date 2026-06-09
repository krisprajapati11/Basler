using System;
using System.Xml;

namespace ConfigEditor.Common
{
    /// <summary>
    /// Small helpers shared between repositories.
    /// Keeps XPath / boolean conventions in one place so all XML files behave the same way.
    /// </summary>
    internal static class XmlExtensions
    {
        /// <summary>Returns the inner text of the first node anywhere in <paramref name="doc"/> with the given tag name, or "".</summary>
        public static string GetNode(this XmlDocument doc, string tag)
            => doc.SelectSingleNode("//" + tag)?.InnerText ?? "";

        /// <summary>Returns the inner text of the immediate child element with the given name under <paramref name="node"/>, or "".</summary>
        public static string ChildText(this XmlNode node, string name)
            => node[name]?.InnerText ?? "";

        /// <summary>
        /// Walks (and creates if missing) the elements along <paramref name="xpath"/>
        /// starting from the document element, then writes <paramref name="value"/> into the leaf.
        /// The first path segment is assumed to be the document element name and is skipped.
        /// </summary>
        public static void SetNode(this XmlDocument doc, string xpath, string value)
        {
            string[] parts  = xpath.Split('/');
            XmlNode  current = doc.DocumentElement;

            foreach (string part in parts)
            {
                if (part == doc.DocumentElement.Name) continue;

                XmlNode next = current.SelectSingleNode(part);
                if (next == null)
                {
                    next = doc.CreateElement(part);
                    current.AppendChild(next);
                }
                current = next;
            }

            current.InnerText = value;
        }

        /// <summary>Creates a child element with the given name and inner text under <paramref name="parent"/>.</summary>
        public static void AppendChild(this XmlDocument doc, XmlElement parent, string name, string value)
        {
            XmlElement el = doc.CreateElement(name);
            el.InnerText = value;
            parent.AppendChild(el);
        }

        /// <summary>Case-insensitive "true" parse used when reading XML checkbox values.</summary>
        public static bool IsTrue(string value)
            => string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);

        /// <summary>Canonical lowercase "true"/"false" used when writing XML checkbox values.</summary>
        public static string BoolText(bool value) => value ? "true" : "false";
    }
}
