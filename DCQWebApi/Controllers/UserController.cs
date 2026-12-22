using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DCQWebApi.Models;

namespace DCQWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
       
       static List<User> users = new List<User>
       {
           new User { Id = 1, UserName = "Kent", FirstName = "Kenta", LastName = "Shimoda", Gender = "Male", Address = "#26-24th st. West Bajac-Bajac Olongapo City Zambales 2200", ContactNumber = "09284283830" },
           new User { Id = 2, UserName = "Chen", FirstName = "LJ Miracle", LastName = "Villanueva", Gender = "Female", Address = "#1 Block 7 Gordon Heights Olongapo City Zambales 2200", ContactNumber = "09284283831" },
           new User { Id = 3, UserName = "John", FirstName = "John", LastName = "Doe", Gender = "Male", Address = "#89 Pag-Asa st. Purok 4 New Cabalan Olongapo City Zambales 2200", ContactNumber = "09284283832" },
       };
       
       [HttpGet]
       public async Task<ActionResult<List<User>>> GetUsers()
        => await Task.FromResult(Ok(users));
    }
}
