using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StrawberryCount.Models;

public class Poll{
  [Key]
  public required string Id {get; set;}
  public required List<string> Options {get; set;}

  // Need to make sure that user ID is defined anyway
  public virtual User? User {get; set;}
  [ForeignKey("User")]
  public required string UserId {get; set;}

}