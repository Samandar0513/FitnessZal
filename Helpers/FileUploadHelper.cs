// ============================================
// Helpers/FileUploadHelper.cs
// TVShop kabi rasm yuklash uchun
// ============================================
namespace FitnessZal.Helpers
{
    public static class FileUploadHelper
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const long MaxFileSize = 5 * 1024 * 1024; // 5MB

        /// <summary>
        /// Rasmni yuklaydi va fayl nomini qaytaradi
        /// </summary>
        public static async Task<string?> UploadImageAsync(IFormFile file, string folder, IWebHostEnvironment environment)
        {
            if (file == null || file.Length == 0)
                return null;

            // Fayl kengaytmasini tekshirish
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException($"Faqat {string.Join(", ", AllowedExtensions)} formatdagi fayllar qabul qilinadi.");
            }

            // Fayl hajmini tekshirish
            if (file.Length > MaxFileSize)
            {
                throw new InvalidOperationException($"Fayl hajmi {MaxFileSize / 1024 / 1024}MB dan oshmasligi kerak.");
            }

            // Unikal fayl nomi yaratish
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";

            // Yuklash papkasi yo'lini olish
            var uploadsFolder = Path.Combine(environment.WebRootPath, "images", folder);

            // Papka yo'q bo'lsa yaratish
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // To'liq fayl yo'li
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Faylni yuklash
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Faqat fayl nomini qaytarish
            return uniqueFileName;
        }

        /// <summary>
        /// Eski rasmni o'chiradi
        /// </summary>
        public static void DeleteImage(string? fileName, string folder, IWebHostEnvironment environment)
        {
            if (string.IsNullOrEmpty(fileName))
                return;

            var filePath = Path.Combine(environment.WebRootPath, "images", folder, fileName);

            if (File.Exists(filePath))
            {
                try
                {
                    File.Delete(filePath);
                }
                catch (Exception)
                {
                    // Log qilish mumkin, lekin xatolik bermaydi
                }
            }
        }

        /// <summary>
        /// Rasm mavjudligini tekshiradi
        /// </summary>
        public static bool ImageExists(string? fileName, string folder, IWebHostEnvironment environment)
        {
            if (string.IsNullOrEmpty(fileName))
                return false;

            var filePath = Path.Combine(environment.WebRootPath, "images", folder, fileName);
            return File.Exists(filePath);
        }

        /// <summary>
        /// Rasm URL'ini qaytaradi
        /// </summary>
        public static string GetImageUrl(string? fileName, string folder, string defaultImage = "/images/default.jpg")
        {
            if (string.IsNullOrEmpty(fileName))
                return defaultImage;

            return $"/images/{folder}/{fileName}";
        }

        /// <summary>
        /// Bir nechta rasmlarni o'chiradi
        /// </summary>
        public static void DeleteImages(IEnumerable<string> fileNames, string folder, IWebHostEnvironment environment)
        {
            foreach (var fileName in fileNames.Where(f => !string.IsNullOrEmpty(f)))
            {
                DeleteImage(fileName, folder, environment);
            }
        }

        /// <summary>
        /// Rasm formatini validatsiya qiladi (faylni yuklashdan oldin)
        /// </summary>
        public static bool ValidateImageFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
                return false;

            if (file.Length > MaxFileSize)
                return false;

            return true;
        }

        /// <summary>
        /// Bir nechta rasmni validatsiya qiladi
        /// </summary>
        public static (bool IsValid, string ErrorMessage) ValidateImages(IEnumerable<IFormFile> files)
        {
            var filesList = files.ToList();

            if (!filesList.Any())
                return (false, "Hech qanday fayl tanlanmagan");

            foreach (var file in filesList)
            {
                if (!ValidateImageFile(file))
                {
                    var extension = Path.GetExtension(file.FileName);
                    if (!AllowedExtensions.Contains(extension.ToLowerInvariant()))
                        return (false, $"Fayl {file.FileName} noto'g'ri formatda. Faqat {string.Join(", ", AllowedExtensions)} formatlar qabul qilinadi.");

                    if (file.Length > MaxFileSize)
                        return (false, $"Fayl {file.FileName} juda katta. Maksimal hajm: {MaxFileSize / 1024 / 1024}MB");
                }
            }

            return (true, string.Empty);
        }
    }
}