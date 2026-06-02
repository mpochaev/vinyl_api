using Microsoft.AspNetCore.Mvc;
using VinylApi.Models;

namespace VinylApi.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private static readonly List<User> Users = new()
    {
        new User { Id = 1, Login = "admin", Email = "admin@example.com", Role = "admin" },
        new User { Id = 2, Login = "buyer", Email = "buyer@example.com", Role = "client" }
    };

    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll() => Users;

    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        var user = Users.FirstOrDefault(x => x.Id == id);
        return user is null ? NotFound() : user;
    }
}
