using Microsoft.AspNetCore.Mvc;
using VinylApi.Models;

namespace VinylApi.Controllers;

[ApiController]
[Route("api/records")]
public class RecordsController : ControllerBase
{
    private static readonly List<VinylRecord> Records = new()
    {
        new VinylRecord { Id = 1, Title = "Kind of Blue", Artist = "Miles Davis", Genre = "Jazz", Price = 35.50m, Quantity = 4 },
        new VinylRecord { Id = 2, Title = "Abbey Road", Artist = "The Beatles", Genre = "Rock", Price = 29.90m, Quantity = 7 }
    };

    [HttpGet]
    public ActionResult<IEnumerable<VinylRecord>> GetAll() => Records;

    [HttpGet("{id:int}")]
    public ActionResult<VinylRecord> GetById(int id)
    {
        var record = Records.FirstOrDefault(x => x.Id == id);
        return record is null ? NotFound() : record;
    }
}
