using FileApi.DTOs;

namespace FileApi.Managers.Interfaces
{
    public interface IFileManager
    {
        Task<ApiResponseDto> ProcessFileAsync(FileProcessRequestDto request);
    }
}