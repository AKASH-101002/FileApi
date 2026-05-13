namespace FileApi.Models
{
    public class FileAddenda
    {
        public int Id { get; set; }

        public int FileId { get; set; }

        public int TransactionId { get; set; }

        public string Addenda { get; set; } = string.Empty;
    }
}