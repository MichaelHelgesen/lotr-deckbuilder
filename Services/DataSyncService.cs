using lotr_deckbuilder.Clients;
using lotr_deckbuilder.Data;
namespace lotr_deckbuilder.Services
{
    internal class DataSyncService(MarvelCdbClient apiClient, JsonFileStorage storage)
    {
        public async Task SyncAsync()
        {
            var coreJson = await apiClient.GetCardsRawAsync();
            await storage.SaveAsync("Coreset2.json", coreJson);

            var packsJson = await apiClient.GetPacksRawAsync();
            await storage.SaveAsync("Packs2.json", packsJson);
        }
    }
}
