using Microsoft.AspNetCore.Mvc;
using CarInventory.Application.DTOs.Car;
using CarInventory.Application.Services;

namespace CarInventory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly CarService _carService;

    public CarsController(CarService carService)
    {
        _carService = carService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cars = await _carService.GetAllCarsAsync();
        return Ok(cars);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var car = await _carService.GetCarByIdAsync(id);

        if (car == null)
            return NotFound();

        return Ok(car);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCarDto dto)
    {
        try
        {
            var car = await _carService.CreateCarAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = car.Id }, car);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateCarDto dto)
    {
        try
        {
            var updated = await _carService.UpdateCarAsync(id, dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _carService.DeleteCarAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}