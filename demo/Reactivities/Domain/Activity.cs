using System;

namespace Domain;

// this represent table in DB
public class Activity
{
    // entity prop needs to be public if we want to acces from outside 
    public string Id { get; set; } = Guid.NewGuid().ToString(); // entity frame work will pick up as primary key or you could manually defined by [Key]
    public string? Title { get; set; } // nullable add ? to make optional 
    public DateTime Date { get; set; }
    public required string Description { get; set; } // required can't be null 
    public required string Category { get; set; }
    public bool IsCandelled { get; set; }

    // location props 
    public required string City { get; set; }
    public required string Venue { get; set; }
    public double Latitude { get; set; } 
    public double Longitude { get; set; }
}
