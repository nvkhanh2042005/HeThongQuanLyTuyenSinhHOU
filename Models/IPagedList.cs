namespace TuyenSinhOnline.Models
{
    public interface IPagedList
    {
        int PageIndex { get; }
        int TotalPages { get; }
        int TotalCount { get; }
    }
}