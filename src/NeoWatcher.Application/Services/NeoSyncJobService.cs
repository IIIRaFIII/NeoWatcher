using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NeoWatcher.Application.Services;

/// <summary>
/// BackgroundService — фоновый сервис, который работает постоянно.
/// Он запускает синхронизацию по расписанию.
/// </summary>
public class NeoSyncJobService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NeoSyncJobService> _logger;

    public NeoSyncJobService(
        IServiceScopeFactory scopeFactory,
        ILogger<NeoSyncJobService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        //_logger.Information("NeoSyncJobService запущен.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Создаём новый Scope для каждого запуска синхронизации
                using var scope = _scopeFactory.CreateScope();

                // Получаем сервис из текущего Scope
                var neoSyncService = scope.ServiceProvider.GetRequiredService<NeoSyncService>();

                //_logger.Information("Запускаем синхронизацию с NASA...");
                await neoSyncService.FetchAndSyncAsync();
                //_logger.Information("Синхронизация успешно завершена.");
            }
            catch (Exception ex)
            {
                //_logger.Error(ex, "Ошибка во время выполнения синхронизации");
            }

            // Для теста — каждые 30 секунд. Позже поменяем на 12 часов
            await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
        }
    }
}