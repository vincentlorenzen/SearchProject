using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OpenApi;
using Shared.Model;


namespace SearchApi;
    public class SearchLogic
    {
        private IDatabase mDatabase;

        // all words from the database in a cache. The key is the
        // word itself and the value is the id.
        private Dictionary<string, int> mWords;

        public SearchLogic(IDatabase database) {
            mDatabase = database;
        }

        /* Perform search of documents containing words from query. The result will
         * contain details about amost maxAmount of documents.
         */
        public Shared.Model.SearchResult Search(String[] query, int? maxAmount, bool caseSensitive)
        {
            List<string> ignored;

            DateTime start = DateTime.Now;

            // Convert words to wordids
            var wordIds = GetWordIds(query, caseSensitive, out ignored);

            if (wordIds.Count == 0) // no words present in index
                 return new Shared.Model.SearchResult() { Query = query, 
                                           NoOfHits = 0,
                                           DocumentHits = new List<DocumentHit>(), 
                                           Ignored = ignored, 
                                           TimeUsed = DateTime.Now - start};
            
            // perform the search - get all docIds
            var docIds =  mDatabase.GetDocuments(wordIds);

            // get ids for the first maxAmount
            int take = maxAmount.HasValue ? Math.Min(maxAmount.Value, docIds.Count) : docIds.Count;

            var top = new List<int>();
            for (int i = 0; i < take; i++)
                top.Add(docIds[i].docId);

            // compose the result.
            // all the documentHit
            List<DocumentHit> docresult = new List<DocumentHit>();
            int idx = 0;
            foreach (var docId in top)
            {
                BEDocument doc = mDatabase.GetDocDetails(docId);
                var missing = mDatabase.GetMissing(doc.Id, wordIds);
                missing.AddRange(ignored);
                var docHit = new DocumentHit { Document = doc, NoOfHits = docIds[idx++].hits, Missing = missing };
                docresult.Add(docHit);
            }

            return new Shared.Model.SearchResult{ Query = query, 
                                     NoOfHits = docIds.Count,
                                     DocumentHits = docresult, 
                                     Ignored = ignored, 
                                     TimeUsed = DateTime.Now - start };
        }
        
        /// <summary>
        /// Get id's for words in [query]. [outIgnored] contains those word from query that is
        /// not present in any document.
        /// </summary>
        private List<int> GetWordIds(string[] query, bool caseSensitive, out List<string> outIgnored)        {
            if (mWords == null)
                mWords = mDatabase.GetAllWords();
            var res = new List<int>();
            var ignored = new List<string>();

            foreach (var aWord in query)
            {
                if (caseSensitive)
                {
                    if (mWords.ContainsKey(aWord))
                        res.Add(mWords[aWord]);
                    else
                        ignored.Add(aWord);
                }
                else
                {
                    // case insensitive søgning
                    var match = mWords.Keys
                        .FirstOrDefault(w => w.Equals(aWord, StringComparison.OrdinalIgnoreCase));

                    if (match != null)
                        res.Add(mWords[match]);
                    else
                        ignored.Add(aWord);
                }
            }
            outIgnored = ignored;
            return res;
        }
    }
