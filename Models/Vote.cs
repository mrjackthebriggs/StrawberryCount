using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StrawberryCount.Models;

public class Vote{
  [Key]
  public int Id {get;set;}
  
  // Foreign Key, Id needs to be defined no matter what
  public virtual Poll? Poll {get; set;}
  [ForeignKey("poll")]
  public required string PollId {get;set;}

  public required string Option {get;set;}

  // User ID needs to be defrined no matter what
  public virtual User? User {get; set;}
  [ForeignKey("User")]
  public required string UserId {get; set;}

}