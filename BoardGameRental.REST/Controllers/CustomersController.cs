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
[Route("api/customers")]
public sealed class CustomersController(ICrudServiceAsync<RentalCustomerModel> service) : ControllerBase
{
    [Authorize(Policy = RentalRoles.ManageCatalog)]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerResponse>>> GetAll(
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int amount = 10)
    {
        var items = await service.ReadAllAsync(page, amount);
        return Ok(items.Select(ToResponse).ToArray());
    }

    [Authorize(Policy = RentalRoles.ManageCatalog)]
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerResponse>> GetById(Guid id)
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
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> Create(CustomerRequest request)
    {
        var item = ToEntity(Guid.NewGuid(), request);
        if (!await service.CreateAsync(item))
        {
            return Conflict();
        }

        if (!await SaveCustomer())
        {
            return DuplicateMemberNumber();
        }

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, ToResponse(item));
    }

    [Authorize(Policy = RentalRoles.ManageCatalog)]
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, CustomerRequest request)
    {
        if (!await service.UpdateAsync(ToEntity(id, request)))
        {
            return NotFound();
        }

        return await SaveCustomer() ? NoContent() : DuplicateMemberNumber();
    }

    [Authorize(Policy = RentalRoles.DeleteRecords)]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (!await service.RemoveAsync(new RentalCustomerModel { Id = id }))
        {
            return NotFound();
        }

        await service.SaveAsync();
        return NoContent();
    }

    private async Task<bool> SaveCustomer()
    {
        try
        {
            return await service.SaveAsync();
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqliteException
            { SqliteExtendedErrorCode: 2067 })
        {
            return false;
        }
    }

    private ConflictObjectResult DuplicateMemberNumber() =>
        Conflict(new ProblemDetails
        {
            Title = "Клієнт із таким номером уже існує.",
            Status = StatusCodes.Status409Conflict
        });

    private static RentalCustomerModel ToEntity(Guid id, CustomerRequest request) =>
        new()
        {
            Id = id,
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            MemberNumber = request.MemberNumber.Trim()
        };

    private static CustomerResponse ToResponse(RentalCustomerModel item) =>
        new(item.Id, item.FullName, item.Email, item.MemberNumber);
}
