using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NeoWatcher.Domain.Dto;
using NeoWatcher.Domain.Entity.NearEarthObject;
using NeoWatcher.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NeoWatcher.WebApi.Controllers;

[ApiController]
[Route("api/neo")]
public class NearEarthObjectController : ControllerBase
{
    private readonly INearEarthObjectService _neoService;

    public NearEarthObjectController(INearEarthObjectService neoService)
    {
        _neoService = neoService;
    }

    /// <summary>
    /// Получить NEO по Id
    /// GET /api/neo/{id}
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<NearEarthObjectResponseDto>> GetById(string id)
    {
        // Создаём строго типизированный Id через фабрику
        var neoIdResult = NearEarthObjectId.Create(id);
        if (neoIdResult.IsFailure)
        {
            return BadRequest(neoIdResult.Error);
        }

        var result = await _neoService.GetByIdAsync(neoIdResult.Value);

        return result is not null
            ? Ok(result)
            : NotFound($"NEO с id {id} не найден");
    }

    /// <summary>
    /// Создать новый NEO
    /// POST /api/neo
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] NearEarthObjectRequestDto dto)
    {
        if (dto == null)
            return BadRequest("Объект не может быть null");

        await _neoService.UpsertAsync(dto);
        return Ok("NEO успешно создан");
    }

    /// <summary>
    /// Обновить существующий NEO
    /// PUT /api/neo
    /// </summary>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update([FromBody] NearEarthObjectRequestDto dto)
    {
        if (dto == null)
            return BadRequest("Объект не может быть null");

        await _neoService.UpsertAsync(dto);
        return Ok("NEO успешно обновлён");
    }

    /// <summary>
    /// Получить все NEO за период
    /// GET /api/neo/range?from=2024-05-01&to=2024-05-05
    /// </summary>
    [HttpGet("range")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<NearEarthObjectResponseDto>>> GetByDateRange(
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to)
    {
        if (from > to)
            return BadRequest("Дата 'from' не может быть позже 'to'");

        var list = await _neoService.GetByDateRangeAsync(from, to);
        return Ok(list);
    }
}