namespace FileApi.Models
{
    public class File
    {
        public int Id { get; set; }

        public byte[] FileData { get; set; } = Array.Empty<byte>();
    }
}