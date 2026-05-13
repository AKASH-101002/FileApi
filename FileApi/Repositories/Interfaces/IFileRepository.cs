using FileApi.Models;

namespace FileApi.Repositories.Interfaces
{
    public interface IFileRepository
    {
        Task<byte[]> GetFileDataByIdAsync(int fileId);

        Task<int> InsertTransactionAsync(FileTransaction transaction);

        Task InsertAddendaAsync(FileAddenda addenda);
    }
}