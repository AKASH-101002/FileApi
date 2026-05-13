using FileApi.Managers.Interfaces;
using FileApi.Repositories.Interfaces;

namespace FileApi.Managers
{
    public partial class FileManager : IFileManager
    {
        private readonly IFileRepository _fileRepository;
        private readonly ILogger<FileManager> _logger;

        public FileManager(
            IFileRepository fileRepository,
            ILogger<FileManager> logger)
        {
            _fileRepository = fileRepository;
            _logger = logger;
        }
    }
}