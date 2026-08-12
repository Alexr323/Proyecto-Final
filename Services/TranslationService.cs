using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Babelz.Services
{
    internal class TranslationService
    {
        private readonly HttpClient client = new HttpClient();

        public async Task<string> TranslateText(string text, string source, string target)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "";

            // Une las líneas artificiales creadas por el OCR.
            text = Regex.Replace(text, @"\s+", " ").Trim();

            List<string> chunks = SplitText(text, 450);
            List<string> translations = new List<string>();

            foreach (string chunk in chunks)
            {
                string url =
                    $"https://api.mymemory.translated.net/get?q={WebUtility.UrlEncode(chunk)}&langpair={source}|{target}";

                string result = await client.GetStringAsync(url);

                JObject json = JObject.Parse(result);

                string translated =
                    json["responseData"]?["translatedText"]?.ToString();

                if (string.IsNullOrWhiteSpace(translated))
                    translated = chunk;

                translations.Add(translated);
            }

            return string.Join(" ", translations);
        }

        private List<string> SplitText(string text, int maxLength)
        {
            List<string> chunks = new List<string>();

            string remaining = text.Trim();

            while (remaining.Length > maxLength)
            {
                int cutPosition = remaining.LastIndexOf(' ', maxLength);

                if (cutPosition <= 0)
                    cutPosition = maxLength;

                string chunk = remaining
                    .Substring(0, cutPosition)
                    .Trim();

                if (!string.IsNullOrWhiteSpace(chunk))
                    chunks.Add(chunk);

                remaining = remaining
                    .Substring(cutPosition)
                    .Trim();
            }

            if (!string.IsNullOrWhiteSpace(remaining))
                chunks.Add(remaining);

            return chunks;
        }
    }
}