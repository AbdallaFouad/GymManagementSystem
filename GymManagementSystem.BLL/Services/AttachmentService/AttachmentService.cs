using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.AttachmentService
{
    public class AttachmentService : IAttachmentService
    {
        private readonly long _maxFileSize = 5 * 1024 * 1024;
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png" };
        private readonly ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _env;

        public AttachmentService(ILogger<AttachmentService> logger,
                                  IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

 
        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream == null || fileStream.Length == 0 || !fileStream.CanRead)
            {
                return null;
            }
            if (fileStream.Length > _maxFileSize)
            {
                _logger.LogWarning($"Upload rejected: File is too large ({fileStream.Length}) bytes.");
                return null;
            }
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !_allowedExtensions.Contains(extension))
            {
                _logger.LogWarning($"Upload rejected: File extension '{extension}' is not allowed.");
                return null;
            }

            var folderPath = Path.Combine(_env.ContentRootPath, folderName);

            Directory.CreateDirectory(folderPath);

            var storedFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(folderPath, storedFileName);

            try 
            {
                await using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write,FileShare.None);
                await fileStream.CopyToAsync(fs, ct);
                return storedFileName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while uploading the file {fileName}.");
                return null;
            }

        }
        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
            {
                _logger.LogWarning("Delete operation failed: File name or folder name is null or empty.");
                return false;
            }
            try
            {
                var folderPath = Path.Combine(_env.ContentRootPath, folderName, Path.GetFileName(fileName));
                if (!File.Exists(folderPath))
                    return false;
                File.Delete(folderPath);
                return true;
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, $"Error occurred while deleting the file {fileName}.");
                return false;
            }
        }

        public (Stream stream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
            {
                _logger.LogWarning("GetFile operation failed: File name or folder name is null or empty.");
                return null;
            }

            var filePath = Path.Combine(_env.ContentRootPath, folderName, Path.GetFileName(fileName));

            if (!File.Exists(filePath))
            {
                _logger.LogWarning($"GetFile operation failed: File {fileName} not found in folder {folderName}.");
                return null;
            }

            var contentType = Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            var steam = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (steam, contentType);
        }
    }
}
