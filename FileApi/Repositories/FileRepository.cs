using Dapper;
using FileApi.Models;
using FileApi.Repositories.Interfaces;
using FileApi.Services;

namespace FileApi.Repositories
{
    public class FileRepository : IFileRepository
    {
        private readonly DBService _dbService;
        private readonly IConfiguration _configuration;

        public FileRepository(
            DBService dbService,
            IConfiguration configuration)
        {
            _dbService = dbService;
            _configuration = configuration;
        }

        public async Task<byte[]> GetFileDataByIdAsync(int fileId)
        {
            var parameters = new
            {
                FileId = fileId
            };

            var storedProcedure =
                _configuration["StoredProcedures:GetFileDataById"];

            var result = await _dbService.QueryAsync<FileDataResult>(
                storedProcedure,
                parameters);

            var file = result.FirstOrDefault(); 

            if (file == null)
            {
                return Array.Empty<byte>();
            }

            return file.FileData;
        }

        public async Task<int> InsertTransactionAsync(
            FileTransaction transaction)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@Name", transaction.Name);
            parameters.Add("@RoutingNumber", transaction.RoutingNumber);
            parameters.Add("@AccountNumber", transaction.AccountNumber);
            parameters.Add("@TransactionCode", transaction.TransactionCode);
            parameters.Add("@Amount", transaction.Amount);
            parameters.Add("@ConvenienceFee", transaction.ConvenienceFee);
            parameters.Add("@EntrySubClassCode", transaction.EntrySubClassCode);
            parameters.Add("@FileId", transaction.FileId);
            parameters.Add("@CreatedBy", transaction.CreatedBy);
            parameters.Add("@AddendaIndicator", transaction.AddendaIndicator);

            var storedProcedure =
                _configuration["StoredProcedures:InsertTransaction"];

            return await _dbService.ExecuteInsertWithOutputAsync(
                storedProcedure,
                parameters,
                "@TransactionId");
        }

        public async Task InsertAddendaAsync(FileAddenda addenda)
        {
            var parameters = new
            {
                FileId = addenda.FileId,
                TransactionId = addenda.TransactionId,
                Addenda = addenda.Addenda
            };

            var storedProcedure =
                _configuration["StoredProcedures:InsertAddenda"];

            await _dbService.ExecuteAsync(
                storedProcedure,
                parameters);
        }
    }

    // Helper Model
    public class FileDataResult
    {
        public byte[] FileData { get; set; }
    }
}