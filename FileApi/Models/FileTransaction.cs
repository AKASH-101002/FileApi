using System.ComponentModel.DataAnnotations;

namespace FileApi.Models
{
    public class FileTransaction
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        [RegularExpression(@"^\d{9}$")]
        public string RoutingNumber { get; set; } = string.Empty;

        [RegularExpression(@"^\d{1,17}$")]
        public string AccountNumber { get; set; } = string.Empty;

        public string TransactionCode { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        [Range(0, 999999.99)]
        public decimal ConvenienceFee { get; set; }

        public string EntrySubClassCode { get; set; } = string.Empty;

        public int FileId { get; set; }

        public string CreatedBy { get; set; } = string.Empty;

        public int AddendaIndicator { get; set; }

    }
}