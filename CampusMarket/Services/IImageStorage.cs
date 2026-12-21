namespace CampusMarket.Services;

public interface IImageStorage
{
    string? ValidateImage(IFormFile file);
    Task<string> SaveImageAsync(IFormFile file);
    void DeleteImage(string imageUrl);
}