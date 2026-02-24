using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Shared;

namespace Indexer;
    public class App
    {
        public void Run()
        {
            IDatabase db = GetDatabase();
            Crawler crawler = new Crawler(db);

            var root = new DirectoryInfo(Config.FOLDER);

            DateTime start = DateTime.Now;

            crawler.IndexFilesIn(root, new List<string> { ".txt"});        

            TimeSpan used = DateTime.Now - start;
            Console.WriteLine("DONE! used " + used.TotalMilliseconds);

            Console.WriteLine($"Indexed {db.DocumentCounts} documents");
            Console.WriteLine($"Number of word occurrences indexed: {db.TotalOccurrences}");

            Console.Write("How many words do you want to see? ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n < 0)
            {
                Console.Write("Please enter a non-negative integer: ");
            }

            foreach (var (word, id, freq) in db.GetTopWords(n))
            {
                Console.WriteLine($"<{word}, {id}> - {freq}");
            }
        }

        private IDatabase GetDatabase()
        {
            Console.Write("Use SQLite (1) or Postgres (2) database?");
            string input = Console.ReadLine();
            if (input.Equals("1"))
                return new DatabaseSqlite();
            else if (input.Equals("2"))
                return null;
            Console.WriteLine("Wrong input - try again...");
            return GetDatabase();
        }
    }