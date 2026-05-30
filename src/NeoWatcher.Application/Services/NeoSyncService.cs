using NeoWatcher.Domain.Dto;
using NeoWatcher.Domain.Interfaces.Services;
using System;
using System.Threading.Tasks;

namespace NeoWatcher.Application.Services;

/// <summary>
/// Главный сервис синхронизации (Этап 1 по ТЗ)
/// </summary>
public class NeoSyncService
{
    private readonly INearEarthObjectService _neoService;
    private readonly NasaApiClient _nasaClient;

    public NeoSyncService(
        INearEarthObjectService neoService,
        NasaApiClient nasaClient)
    {
        _neoService = neoService;
        _nasaClient = nasaClient;
    }

    public async Task FetchAndSyncAsync()
    {
        try
        {
            Console.WriteLine("=== Начало синхронизации с NASA API ===");

            // Получаем уже готовые DTO
            var requestDtos = await _nasaClient.GetRecentNeoObjectsAsync();

            int processed = 0;

            foreach (var dto in requestDtos)
            {
                await _neoService.UpsertAsync(dto);
                processed++;
            }

            Console.WriteLine($"Синхронизация завершена. Обработано объектов: {processed}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка синхронизации: {ex.Message}");
            throw;
        }
    }
}