using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConfigEditor.Services.ImageProcessing
{
    /// <summary>
    /// HTTP-based <see cref="IImageProcessor"/> for the existing /api/scan endpoint.
    /// POSTs a base64 JPEG plus the class name and reads back a processed image
    /// from any of the supported response fields ("cropped_image", "image", "returned_image").
    /// </summary>
    public class ScanApiClient : IImageProcessor
    {
        private static readonly HttpClient _http = new HttpClient();

        public string ApiUrl { get; set; }

        public ScanApiClient(string apiUrl) { ApiUrl = apiUrl; }

        public async Task<Bitmap> ProcessAsync(Bitmap image, string className)
        {
            string base64    = EncodeJpegBase64(image);
            string dataUri   = "data:image/jpeg;base64," + base64;

            var payload = new { class_name = className, image = dataUri };
            string json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _http.PostAsync(ApiUrl, content);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("API Error: " + response.StatusCode);
                return null;
            }

            string body = await response.Content.ReadAsStringAsync();
            using (JsonDocument doc = JsonDocument.Parse(body))
            {
                string returnedBase64 = ExtractImage(doc.RootElement);
                if (string.IsNullOrEmpty(returnedBase64)) return null;

                returnedBase64 = StripDataUriPrefix(returnedBase64);
                return DecodeBitmap(returnedBase64);
            }
        }

        private static string ExtractImage(JsonElement root)
        {
            if (root.TryGetProperty("cropped_image",  out JsonElement a)) return a.GetString();
            if (root.TryGetProperty("image",          out JsonElement b)) return b.GetString();
            if (root.TryGetProperty("returned_image", out JsonElement c)) return c.GetString();
            return null;
        }

        private static string StripDataUriPrefix(string value)
        {
            if (string.IsNullOrEmpty(value) || !value.StartsWith("data:image"))
                return value;
            int comma = value.IndexOf(',');
            return comma >= 0 ? value.Substring(comma + 1) : value;
        }

        private static string EncodeJpegBase64(Bitmap bmp)
        {
            using (var ms = new MemoryStream())
            {
                bmp.Save(ms, ImageFormat.Jpeg);
                return Convert.ToBase64String(ms.ToArray());
            }
        }

        private static Bitmap DecodeBitmap(string base64)
        {
            byte[] bytes = Convert.FromBase64String(base64);
            using (var ms = new MemoryStream(bytes))
            {
                return new Bitmap(ms);
            }
        }
    }
}
