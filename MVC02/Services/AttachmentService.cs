using Microsoft.Identity.Client.Utils;
using MVC02.Services.Contracts;

namespace MVC02.Services
{
    public class AttachmentService : IAttachmentService
    {
        private readonly ILogger _logger;
        private readonly IWebHostEnvironment _env;

        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = [".jpeg", ".jpg", ".png"];

        public AttachmentService(ILogger <AttachmentService>logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }


        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName , CancellationToken ct=default!)
        {
            if (fileStream is null || !fileStream.CanRead)
                return null!;

            if (fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning("Rejected Upload because file is too large");
                return null!;

            }
            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            if(!AllowedExtensions.Contains(extension) || string.IsNullOrEmpty(extension))
            {
                _logger.LogWarning("Rejected Upload because file  extension is not allowed");
                return null!;

            }

            var folderFullPath = Path.Combine(_env.ContentRootPath,folderName);

            Directory.CreateDirectory(folderFullPath);

            var storedFileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(folderFullPath, storedFileName);

            try 
            {
                await using var fs = new FileStream(filePath,FileMode.CreateNew ,FileAccess.Write , FileShare.None);

                await fileStream.CopyToAsync(fs , ct);

                return storedFileName;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex,"Failed to upload file");

                return null!;

            }
        }
    }
}
