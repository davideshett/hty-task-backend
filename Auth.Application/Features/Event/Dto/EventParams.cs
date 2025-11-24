namespace Auth.Application.Features.Event.Dto;

public class EventParams
{
    private const int MaxPageSize = 50;
    public int PageNumber { get; set; } = 1;
    private int _pageSize = 20;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
    }
    public string Title { get; set; }
    public string Summary { get; set; }
    public DateTime? EventDate { get; set; }
    public string Location { get; set; } 
    public int Capacity { get; set; }
}