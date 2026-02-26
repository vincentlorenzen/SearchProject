using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace ConsoleSearch;
    public class App
    {

        public async Task Run()
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri("http://localhost:5144/");
            Console.WriteLine("Console Search");
            bool caseSensitive = true;
            Console.WriteLine("Commands: /casesensitive=on | /casesensitive=off");
            bool viewTimestamps = true;
            Console.WriteLine("Commands: /timestamp=on | /timestamp=off");
            int? maxResults = 20;
            Console.WriteLine("Commands: /results=15 | /results=all");
            
            while (true)
            {
                Console.WriteLine("enter search terms - q for quit");
                string input = Console.ReadLine();
                if (input.StartsWith("/results=", StringComparison.OrdinalIgnoreCase))
                {
                    var value = input.Substring("/results=".Length).Trim();

                    if (value.Equals("all", StringComparison.OrdinalIgnoreCase))
                    {
                        maxResults = null;
                        Console.WriteLine("Max results: ALL");
                    }
                    else if (int.TryParse(value, out int n) && n > 0)
                    {
                        maxResults = n;
                        Console.WriteLine($"Max results: {n}");
                    }
                    else
                    {
                        Console.WriteLine("Use /results=NUMBER or /results=all");
                    }

                    continue;
                }
                if (input.StartsWith("/timestamp=", StringComparison.OrdinalIgnoreCase))
                {
                    var value = input.Substring("/timestamp=".Length).Trim();

                    if (value.Equals("on", StringComparison.OrdinalIgnoreCase))
                    {
                        viewTimestamps = true;
                        Console.WriteLine("Timestamps in results: ON");
                    }
                    else if (value.Equals("off", StringComparison.OrdinalIgnoreCase))
                    {
                        viewTimestamps = false;
                        Console.WriteLine("Timestamps in results: OFF");
                    }
                    else
                    {
                        Console.WriteLine("Use /timestamp=on or /timestamp=off");
                    }

                    continue; // spring søgning over
                }
                if (input.StartsWith("/casesensitive=", StringComparison.OrdinalIgnoreCase))
                {
                    var value = input.Substring("/casesensitive=".Length).Trim();

                    if (value.Equals("on", StringComparison.OrdinalIgnoreCase))
                    {
                        caseSensitive = true;
                        Console.WriteLine("Case sensitive search: ON");
                    }
                    else if (value.Equals("off", StringComparison.OrdinalIgnoreCase))
                    {
                        caseSensitive = false;
                        Console.WriteLine("Case sensitive search: OFF");
                    }
                    else
                    {
                        Console.WriteLine("Use /casesensitive=on or /casesensitive=off");
                    }

                    continue;
                }
                if (input.Equals("q")) break;

                var query = input.Split(" ", StringSplitOptions.RemoveEmptyEntries);


                var request = new
                {
                    Query = query,
                    MaxAmount = maxResults,
                    CaseSensitive = caseSensitive
                };

                var response = await client.PostAsJsonAsync("api/search", request);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<Shared.Model.SearchResult>();
                if (result == null)
                {
                    Console.WriteLine("No result returned from SearchAPI");
                    continue;
                }

                if (result.Ignored.Count > 0) {
                    Console.WriteLine($"Ignored: {string.Join(',', result.Ignored)}");
                }
                
                int idx = 1;
                foreach (var doc in result.DocumentHits) {
                    Console.WriteLine($"{idx} : {doc.Document.Url} -- contains {doc.NoOfHits} search terms");
                    if (viewTimestamps)
                    {
                        Console.WriteLine("Index time: " + doc.Document.IdxTime);
                    }
                    Console.WriteLine($"Missing: {ArrayAsString(doc.Missing.ToArray())}");
                    idx++;
                }
                Console.WriteLine($"Documents: {result.NoOfHits}. Time: {result.TimeUsed.TotalMilliseconds}");
            }
        }

        string ArrayAsString(string[] s) => s.Length == 0?"[]":$"[{String.Join(',', s)}]";
    }

