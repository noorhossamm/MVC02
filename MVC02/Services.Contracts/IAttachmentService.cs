namespace MVC02.Services.Contracts
{
    public interface IAttachmentService
    {
        public Task<string?> UploadAsync(Stream fileStream , string fileName,string folderName,CancellationToken ct=default!);
    }
}
