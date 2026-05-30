using CSharpFunctionalExtensions;
using NeoWatcher.Domain.Dto;
using NeoWatcher.Domain.Entity.NearEarthObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeoWatcher.Domain.Interfaces.Services
{
    public interface INearEarthObjectService
    {
        /// <summary>
        /// Получить объект по Id (может вернуть null)
        /// </summary>
        Task<NearEarthObjectResponseDto> GetByIdAsync(NearEarthObjectId id);

        /// <summary>
        /// Добавить новый или обновить существующий объект
        /// </summary>
        Task UpsertAsync(NearEarthObjectRequestDto dto);

        /// <summary>
        /// Получить все объекты за период
        /// </summary>
        Task<List<NearEarthObjectResponseDto>> GetByDateRangeAsync(DateOnly from, DateOnly to);
    }
}