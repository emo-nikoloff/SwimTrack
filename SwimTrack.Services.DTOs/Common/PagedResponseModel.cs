namespace SwimTrack.Services.DTOs.Common;

public class PagedResponseModel<T>
{
    public IReadOnlyCollection<T> Items { get; set; } = Array.Empty<T>();

    public bool HasMore { get; set; }
}
