namespace LMSystem.ViewModels
{
    public class BookListItemViewModel
    {
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public DateTime PublishedDate { get; set; }
        public bool IsAvailable { get; set; }
        public int? ActiveBorrowRecordId { get; set; }
    }
}
