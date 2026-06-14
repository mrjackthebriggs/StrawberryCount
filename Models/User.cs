using System.ComponentModel.DataAnnotations;
using System.Net.NetworkInformation;
using Microsoft.EntityFrameworkCore;

namespace StrawberryCount.Models;

public class User{
  [Key]
  public required string Id {set; get;} 
  public string FirstName {get; set;} = "Anonymous";
  public string LastName {get; set;} = "Person";
}