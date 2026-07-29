namespace LMSystem.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalBooks { get; set; }
        public int AvailableBooks { get; set; }
        public int BorrowedBooks { get; set; }
        public int TotalMembers { get; set; }
        public List<BookListItemViewModel> Books { get; set; } = new();
        public List<ActivityItemViewModel> RecentActivities { get; set; } = new();
        public List<UpcomingReturnViewModel> UpcomingReturns { get; set; } = new();
    }

    public class ActivityItemViewModel
    {
        public string Message { get; set; } = string.Empty;
        public string ActivityType { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }

    public class UpcomingReturnViewModel
    {
        public int BorrowRecordId { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string BorrowerName { get; set; } = string.Empty;
        public DateTime BorrowDate { get; set; }
    }
}
