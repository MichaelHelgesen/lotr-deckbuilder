using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;

namespace lotr_deckbuilder.Clients
{
    public class MarvelCdbClient(HttpClient httpClient)
    {
        // BaseAddress settes til "https://marvelcdb.com/api/public/" ved oppstart
        public async Task<string> GetCardsRawAsync()
            => await httpClient.GetStringAsync("cards");

        public async Task<string> GetPacksRawAsync()
            => await httpClient.GetStringAsync("packs");
    }
}
