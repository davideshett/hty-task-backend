namespace Auth.Domain.Entities;

public class Event
{
    public Guid Id { get; set; }
    public string MemberbaseId  { get; set; }
    public string Title { get; set; }
    public string Summary { get; set; }
    public DateTime EventDate { get; set; }
    public string Location { get; set; } 
    public int Capacity { get; set; }
}