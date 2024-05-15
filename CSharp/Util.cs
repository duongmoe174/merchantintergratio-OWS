using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using OWS;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using System.ComponentModel;
using System.Globalization;
namespace UtilOWS
{
    class Util
    {
        public static async Task HttpGetRequest(string url, IDictionary<string, string> headerRequest)
        {
            Console.WriteLine("========== start call http get =========");
            Console.WriteLine(url);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            foreach (var entry in headerRequest)
            {
                string key = entry.Key;
                string value = entry.Value;
                request.Headers.Add(key, value);
            }

            try
            {
                // Get the response
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string result = reader.ReadToEnd();
                    Console.WriteLine(result);
                }
            }
            catch (WebException ex)
            {
                // Handle exceptions
                if (ex.Response is HttpWebResponse errorResponse)
                {
                    Console.WriteLine($"Error: {errorResponse.StatusCode} - {errorResponse.StatusDescription}");
                    // Handle error response
                }
                else
                {
                    Console.WriteLine($"Exception: {ex.Message}");
                }
            }
        }

        public static async Task HttpPutRequest(string url, string content, IDictionary<string, string> headerRequest)
        {
            Console.WriteLine("========== start call http put =========");
            Console.WriteLine(url);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "PUT";
            request.ContentType = "application/json";
            foreach (var entry in headerRequest)
            {
                string key = entry.Key;
                string value = entry.Value;
                request.Headers.Add(key, value);
            }

            // Write the JSON data to the request stream
            using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
            {
                writer.Write(content);
                writer.Flush();
            }

            try
            {
                // Get the response
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string result = reader.ReadToEnd();
                    Console.WriteLine(result);
                }
            }
            catch (WebException ex)
            {
                // Handle exceptions
                if (ex.Response is HttpWebResponse errorResponse)
                {
                    Console.WriteLine($"Error: {errorResponse.StatusCode} - {errorResponse.StatusDescription}");
                    // Handle error response
                }
                else
                {
                    Console.WriteLine($"Exception: {ex.Message}");
                }
            }
        }

        public static async Task HttpPostRequest(string url, string content, IDictionary<string, string> headerRequest)
        {
            Console.WriteLine("========== start call http post =========");
            Console.WriteLine(url);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json";

            foreach (var entry in headerRequest)
            {
                string key = entry.Key;
                string value = entry.Value;
                request.Headers.Add(key, value);
            }

            // Write the JSON data to the request stream
            using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
            {
                writer.Write(content);
                writer.Flush();
            }

            try
            {
                // Get the response
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string result = reader.ReadToEnd();
                    Console.WriteLine(result);
                }
            }
            catch (WebException ex)
            {
                // Handle exceptions
                if (ex.Response is HttpWebResponse errorResponse)
                {
                    Console.WriteLine($"Error: {errorResponse.StatusCode} - {errorResponse.StatusDescription}");
                    // Handle error response
                }
                else
                {
                    Console.WriteLine($"Exception: {ex.Message}");
                }
            }
        }

        public static DateTime ParseIsoStringToDateTime(string isoTime)
        {
            string format = "yyyyMMddTHHmmssZ";

            // Parse the string into a DateTime object
            DateTime parsedDate = DateTime.ParseExact(isoTime, format, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal);
            return parsedDate;
        }

        public static Dictionary<string, string> SortParamsMap(Dictionary<string, string> paramsMap)
        {
            var l = paramsMap.OrderBy(key => key.Key, StringComparer.Ordinal);
            Dictionary<string, string> dictSorted = l.ToDictionary((keyItem) => keyItem.Key, (valueItem) => valueItem.Value);
            return dictSorted;
        }
    }
}