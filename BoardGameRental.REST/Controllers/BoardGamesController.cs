using System.ComponentModel.DataAnnotations;
using BoardGameRental.Common;
using BoardGameRental.Infrastructure.Models;
using BoardGameRental.REST.Models;
using BoardGameRental.REST.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BoardGameRental.REST.Controllers;

[ApiController]
[Route("api/board-games")]
public sealed class BoardGamesController(ICrudServiceAsync<BoardGameModel> service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BoardGameResponse>>> GetAll(
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int amount = 10)
    {
        var items = await service.ReadAllAsync(page, amount);
        return Ok(items.Select(ToResponse).ToArray());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BoardGameResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BoardGameResponse>> GetById(Guid id)
    {
        try
        {
            return Ok(ToResponse(await service.ReadAsync(id)));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Policy = RentalRoles.ManageCatalog)]
    [HttpPost]
    [ProducesResponseType(typeof(BoardGameResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<BoardGameResponse>> Create(BoardGameRequest request)
    {
        var item = ToEntity(Guid.NewGuid(), request);
        if (!await service.CreateAsync(item))
        {
            return Conflict();
        }

        await service.SaveAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, ToResponse(item));
    }

    [Authorize(Policy = RentalRoles.ManageCatalog)]
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, BoardGameRequest request)
    {
        if (!await service.UpdateAsync(ToEntity(id, request)))
        {
            return NotFound();
        }

        await service.SaveAsync();
        return NoContent();
    }

    [Authorize(Policy = RentalRoles.DeleteRecords)]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (!await service.RemoveAsync(new BoardGameModel { Id = id }))
        {
            return NotFound();
        }

        try
        {
            await service.SaveAsync();
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqliteException
            { SqliteExtendedErrorCode: 787 or 1811 })
        {
            return Conflict(new ProblemDetails
            {
                Title = "Гра має доповнення.",
                Status = StatusCodes.Status409Conflict
            });
        }

        return NoContent();
    }

    private static BoardGameModel ToEntity(Guid id, BoardGameRequest request) =>
        new()
        {
            Id = id,
            Title = request.Title.Trim(),
            DailyRate = request.DailyRate!.Value,
            MinimumAge = request.MinimumAge!.Value,
            MinPlayers = request.MinPlayers!.Value,
            MaxPlayers = request.MaxPlayers!.Value,
            DurationMinutes = request.DurationMinutes!.Value
        };

    private static BoardGameResponse ToResponse(BoardGameModel item) =>
        new(item.Id, item.Title, item.DailyRate, item.MinimumAge,
            item.MinPlayers, item.MaxPlayers, item.DurationMinutes);
}
