using Imagekit.Sdk;
namespace Origin_Store.Servies
{
    public class ImageServies
    {
        // 1. Define credentials correctly
        private readonly string _publicKey = "public_FAm9rblaOuczd0PluUIFXLj8IsI=";
        private readonly string _privateKey = "private_y4NF3ZE+phLMvpCDXN6bt8797VY=";
        private readonly string _urlEndPoint = "https://ik.imagekit.io/ixzjvd7hb"; // Replace with your actual ID

        public async Task<string[]> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return ["No file provided"];
            }

            // 2. Initialize the client inside or as a private field
            ImagekitClient imagekit = new ImagekitClient(_publicKey, _privateKey, _urlEndPoint);

            // 3. Convert the IFormFile to a byte array
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            byte[] fileBytes = ms.ToArray();

            // 4. Create the Upload Request
            FileCreateRequest request = new FileCreateRequest
            {
                file = fileBytes,
                fileName = file.FileName // Use the actual name of the uploaded file
            };

            // 5. PERFORM THE UPLOAD
            Result result = await imagekit.UploadAsync(request);

            // 6. Return the URL of the uploaded image
            return [result.url, result.fileId];
        }

        // Delete Img ka bana ra eh hai

        public object deleteImage(string id)
        {
            ImagekitClient imagekit = new ImagekitClient(_publicKey, _privateKey, _urlEndPoint);

            var result = imagekit.DeleteFile(id);
            return result;
        }
    }
}
