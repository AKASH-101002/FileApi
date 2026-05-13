using FileApi.DTOs;
using FileApi.Models;

namespace FileApi.Managers
{
    public partial class FileManager
    {
        public async Task<ApiResponseDto> ProcessFileAsync(FileProcessRequestDto request)
        {
            try
            {
                _logger.LogInformation(
                    "File processing started. FileId: {FileId}, CreatedBy: {CreatedBy}",
                    request.FileId,
                    request.CreatedBy);

                if (request.FileId <= 0)
                {
                    return new ApiResponseDto
                    {
                        Success = false,
                        Message = "Valid FileId is required"
                    };
                }

                if (string.IsNullOrWhiteSpace(request.CreatedBy))
                {
                    return new ApiResponseDto
                    {
                        Success = false,
                        Message = "CreatedBy is required"
                    };
                }

                var fileData = await _fileRepository.GetFileDataByIdAsync(request.FileId);

                if (fileData == null || fileData.Length == 0)
                {
                    return new ApiResponseDto
                    {
                        Success = false,
                        Message = "File not found"
                    };
                }

                using var memoryStream = new MemoryStream(fileData);
                using var reader = new StreamReader(memoryStream);

                bool isHeader = true;

                int transactionCount = 0;
                int addendaCount = 0;
                int skippedRowCount = 0;

                var csvLines = new List<string>();

                while (!reader.EndOfStream)
                {
                    var line = await reader.ReadLineAsync();

                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    if (isHeader)
                    {
                        isHeader = false;
                        continue;
                    }

                    csvLines.Add(line);
                }

                await Parallel.ForEachAsync(
                    csvLines,
                    async (line, cancellationToken) =>
                    {
                        try
                        {
                            var columns = line.Split(',');

                            if (columns.Length < 8)
                            {
                                Interlocked.Increment(ref skippedRowCount);

                                _logger.LogWarning(
                                    "Invalid CSV row skipped. FileId: {FileId}, RowData: {RowData}",
                                    request.FileId,
                                    line);

                                return;
                            }

                            var addendaValue = columns[7].Trim();

                            var transaction = new FileTransaction
                            {
                                Name = columns[0].Trim(),
                                RoutingNumber = columns[1].Trim(),
                                AccountNumber = columns[2].Trim(),
                                TransactionCode = columns[3].Trim(),
                                Amount = Convert.ToDecimal(columns[4].Trim()),
                                ConvenienceFee = Convert.ToDecimal(columns[5].Trim()),
                                EntrySubClassCode = columns[6].Trim(),
                                FileId = request.FileId,
                                CreatedBy = request.CreatedBy,
                                AddendaIndicator = string.IsNullOrWhiteSpace(addendaValue) ? 0 : 1
                            };

                            int transactionId = await _fileRepository.InsertTransactionAsync(transaction);

                            Interlocked.Increment(ref transactionCount);

                            if (!string.IsNullOrWhiteSpace(addendaValue))
                            {
                                var addendaList = addendaValue.Split('~');

                                foreach (var item in addendaList)
                                {
                                    if (string.IsNullOrWhiteSpace(item))
                                        continue;

                                    string cleanedAddenda = RemoveSpecialCharacters(item.Trim());

                                    if (string.IsNullOrWhiteSpace(cleanedAddenda))
                                        continue;

                                    var addenda = new FileAddenda
                                    {
                                        FileId = request.FileId,
                                        TransactionId = transactionId,
                                        Addenda = cleanedAddenda
                                    };

                                    await _fileRepository.InsertAddendaAsync(addenda);

                                    Interlocked.Increment(ref addendaCount);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(
                                ex,
                                "Error occurred while processing CSV row. FileId: {FileId}, RowData: {RowData}",
                                request.FileId,
                                line);

                            Interlocked.Increment(ref skippedRowCount);
                        }
                    });

                return new ApiResponseDto
                {
                    Success = true,
                    Message = "File processed successfully",
                    Data = new
                    {
                        FileId = request.FileId,
                        TransactionCount = transactionCount,
                        AddendaCount = addendaCount,
                        SkippedRowCount = skippedRowCount
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error occurred while processing file. FileId: {FileId}",
                    request.FileId);

                return new ApiResponseDto
                {
                    Success = false,
                    Message = "Error occurred while processing file"
                };
            }
        }
    }
}