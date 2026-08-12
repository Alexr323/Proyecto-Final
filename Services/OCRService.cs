using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Babelz.Services
{
    internal class OCRService
    {
        private readonly string apiKey = "K83013295488957";
        private readonly HttpClient client = new HttpClient();
        public async Task<string> ExtractText(string imagePath)
        {
            using (var form = new MultipartFormDataContent())
            {
                form.Add(new StringContent(apiKey), "apikey");
                form.Add(new StringContent("auto"), "language");
                form.Add(new StringContent("false"), "isOverlayRequired");
                form.Add(new StringContent("true"), "detectOrientation");
                form.Add(new StringContent("true"), "scale");
                form.Add(new StringContent("2"), "OCREngine");

                using (var stream = File.OpenRead(imagePath))
                {
                    var imageContent = new StreamContent(stream);
                    imageContent.Headers.ContentType =
                        new MediaTypeHeaderValue("image/png");

                    form.Add(imageContent, "file", Path.GetFileName(imagePath));

                    HttpResponseMessage response =
                        await client.PostAsync(
                            "https://api.ocr.space/parse/image",
                            form);

                    string result = await response.Content.ReadAsStringAsync();

                    JObject json = JObject.Parse(result);

                    string text = json["ParsedResults"]?[0]?["ParsedText"]?.ToString();

                    return text ?? "";
                }
            }
        }
    }
}
