using Microsoft.EntityFrameworkCore;
using NeoWatcher.Domain.Interfaces.Services;
using NeoWatcher.Domain.Entity.NearEarthObject;
using CSharpFunctionalExtensions;
using NeoWatcher.Domain.Interfaces.Repositories;
using AutoMapper;
using NeoWatcher.Domain.Dto;

namespace NeoWatcher.Application.Services
{
    public class NearEarthObjectService : INearEarthObjectService
    {
        private readonly IBaseRepository<NearEarthObject> _nearEarthObjectRepository;
        private readonly IMapper _mapper;

        public NearEarthObjectService(IBaseRepository<NearEarthObject> nearEarthObjectRepository, IMapper mapper)
        {
            _nearEarthObjectRepository = nearEarthObjectRepository;
            _mapper = mapper;
        }

        public async Task<NearEarthObjectResponseDto> GetByIdAsync(NearEarthObjectId id)
        {
            try
            {
                var entity = await _nearEarthObjectRepository.GetAll()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                {
                    return null;
                }

                // Маппим доменную сущность в DTO для возврата клиенту
                return _mapper.Map<NearEarthObjectResponseDto>(entity);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpsertAsync(NearEarthObjectRequestDto dto)
        {
            try
            {
                //Преобразуем простые данные из DTO в защищённые Value Objects
                var idResult = NearEarthObjectId.Create(dto.Id);
                var nameResult = NearEarthObjectName.Create(dto.Name);
                var velocityResult = VelocityKmH.Create(dto.RelativeVelocity);
                var diameterResult = Diameter.Create(dto.EstimatedDiameterMin, dto.EstimatedDiameterMax);

                //Проверяем, что все Value Objects создались успешно
                if (idResult.IsFailure || nameResult.IsFailure ||
                    velocityResult.IsFailure || diameterResult.IsFailure)
                {
                    throw new ArgumentException("Некорректные входные данные");
                }

                //Создаём доменную сущность через фабрику (DDD-защита)
                var createResult = NearEarthObject.Create(
                    idResult.Value,
                    nameResult.Value,
                    dto.CloseApproachDate,
                    diameterResult.Value,
                    dto.IsPotentiallyHazardous,
                    velocityResult.Value,
                    dto.MissDistanceKm);

                if (createResult.IsFailure)
                {
                    throw new ArgumentException(createResult.Error);
                }

                var neo = createResult.Value;

                // 4. Проверяем, существует ли уже такой объект
                var existing = await _nearEarthObjectRepository.GetAll()
                    .FirstOrDefaultAsync(x => x.Id == neo.Id);

                if (existing == null)
                {
                    await _nearEarthObjectRepository.CreateAsync(neo);
                }
                else
                {
                    _nearEarthObjectRepository.Update(existing);
                }

                await _nearEarthObjectRepository.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Task<List<NearEarthObjectResponseDto>> GetByDateRangeAsync(DateOnly from, DateOnly to)
        {
            throw new NotImplementedException();
        }

        //public async Task<NearEarthObject?> GetByIdAsync(NearEarthObjectId id)
        //{
        //    try
        //    {
        //        return await _nearEarthObjectRepository.GetAll()
        //        .FirstOrDefaultAsync(x => x.Id == id);
        //    }
        //    catch (Exception ex) 
        //    {
        //        throw;
        //    }
        //}

        //public async Task UpsertAsync(NearEarthObject neo)
        //{
        //    try
        //    {
        //        var existing = await _nearEarthObjectRepository.GetAll()
        //            .FirstOrDefaultAsync(x => x.Id == neo.Id);

        //        if (existing == null)
        //        {
        //            await _nearEarthObjectRepository.CreateAsync(neo);
        //            //_logger.Information("Создан новый NEO {Id} — {Name}", neo.Id.Value, neo.Name.Value);
        //        }
        //        else
        //        {
        //            _nearEarthObjectRepository.Update(existing);
        //            //_logger.Information("Обновлён NEO {Id} — {Name}", neo.Id.Value, neo.Name.Value);
        //        }

        //        await _nearEarthObjectRepository.SaveChangesAsync();
        //    }
        //    catch (Exception ex)
        //    {
        //        //_logger.Error(ex, "Ошибка при Upsert NEO {Id}", neo.Id.Value);
        //        throw;
        //    }
        //}

        //public async Task<List<NearEarthObject>> GetByDateRangeAsync(DateOnly from, DateOnly to)
        //{
        //    try
        //    {
        //        return await _nearEarthObjectRepository.GetAll()
        //            .Where(x => x.CloseApproachDate >= from.ToDateTime(TimeOnly.MinValue) &&
        //                        x.CloseApproachDate <= to.ToDateTime(TimeOnly.MaxValue))
        //            .ToListAsync();
        //    }
        //    catch (Exception ex)
        //    {
        //        //_logger.Error(ex, "Ошибка при получении NEO за период {From} — {To}", from, to);
        //        throw;
        //    }
        //}
    }
}