using FileApi.DTOs;
using FileApi.Managers.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FileApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IFileManager _fileManager;

        public FileController(IFileManager fileManager)
        {
            _fileManager = fileManager;
        }

        [HttpPost("process")]
        public async Task<IActionResult> ProcessFile(
            [FromBody] FileProcessRequestDto request)
        {
            var result = await _fileManager.ProcessFileAsync(request);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}