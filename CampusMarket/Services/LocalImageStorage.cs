namespace CampusMarket.Services;

public class LocalImageStorage : IImageStorage
{
    private readonly IWebHostEnvironment _env;

    public LocalImageStorage(IWebHostEnvironment env)
    {
        _env = env;
    }

    public string? ValidateImage(IFormFile file)
    {
        // verificam daca a fost incarcat un fisier
        if (file == null || file.Length == 0)
        {
            return "Imaginea este obligatorie.";
        }

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

        // verificam extensia fisierului incarcat
        if (!allowedExtensions.Contains(fileExtension))
        {
            return "Fisierul trebuie sa fie o imagine (jpg, jpeg, png, webp).";
        }

        // verificam si dimensiunea, sa nu fie mai mare de 5mb
        if (file.Length > 5 * 1024 * 1024)
        {
            return "Imaginea nu poate depasi 5 MB.";
        }

        // fisierul este valid
        return null;
    }

    public async Task<string> SaveImageAsync(IFormFile file)
    {
        // numele fisierului salvat este generat de aplicatie
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = Guid.NewGuid() + fileExtension;

        // folderul wwwroot/uploads se creeaza daca nu exista
        var folderPath = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(folderPath);

        // calea reala de pe disc si calea care se salveaza in baza de date
        var storagePath = Path.Combine(folderPath, fileName);
        var databaseFileName = "/uploads/" + fileName;

        // salvare fisier
        using (var fileStream = new FileStream(storagePath, FileMode.Create))
        {
            await file.CopyToAsync(fileStream);
        }

        return databaseFileName;
    }

    public void DeleteImage(string imageUrl)
    {
        if (string.IsNullOrEmpty(imageUrl))
        {
            return;
        }

        // Path.GetFileName pastreaza doar numele fisierului (fara "/uploads/"),
        // deci nu se poate sterge nimic din afara folderului uploads
        var fileName = Path.GetFileName(imageUrl);
        var storagePath = Path.Combine(_env.WebRootPath, "uploads", fileName);

        if (File.Exists(storagePath))
        {
            File.Delete(storagePath);
        }
    }
}
