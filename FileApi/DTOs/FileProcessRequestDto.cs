namespace FileApi.DTOs
{
    public class FileProcessRequestDto
    {
        public int FileId { get; set; }

        public string CreatedBy { get; set; } = string.Empty;
    }
}