using System.ComponentModel.DataAnnotations;

namespace DCQWebApi.Models;

public class User
{
    public int Id { get; set; }
    public required string UserName { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Gender { get; set; }
    public required string Address { get; set; }
    [Phone]
    public required string ContactNumber { get; set; }
}