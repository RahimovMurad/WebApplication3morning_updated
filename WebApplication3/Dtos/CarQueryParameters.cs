namespace WebApplication3.Dtos
{
    
    public class CarQueryParameters
    {
        private const int MaxPageSize = 100;
        private int _pageSize = 10;

        public string? Model { get; set; }
        public string? Vendor { get; set; }
        public int? MinYear { get; set; }
        public int? MaxYear { get; set; }
        public double? MinEngine { get; set; }
        public double? MaxEngine { get; set; }

        public string? SortBy { get; set; }
        public bool SortDesc { get; set; } = false;

        public int Page { get; set; } = 1;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? 10 : value);
        }
    }
}
