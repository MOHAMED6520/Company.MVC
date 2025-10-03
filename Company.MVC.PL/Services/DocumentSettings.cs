namespace Company.MVC.PL.Services
{
    public static class DocumentSettings
    {
        public static string UploadFile(IFormFile file , string FolderName)
        {
            string folderpath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot/Files", FolderName);

            string filename = $"{Guid.NewGuid()}{file.FileName}";

            string filepath = Path.Combine(folderpath, filename);

            using var stream = new FileStream(filepath, FileMode.Create);

            file.CopyTo(stream);

            return filename;
        }

        public static void DeleteFile(string filename, string FolderName)
        {
            string folderpath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot/Files", FolderName);
            string filepath = Path.Combine(folderpath, filename);
            if (File.Exists(filepath))
            {
                File.Delete(filepath);
            }
        }
    }
}
