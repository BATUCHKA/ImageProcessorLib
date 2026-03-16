using ImageProcessor.Library;
using SkiaSharp;

if (args.Length == 0)
{
  Console.WriteLine("Хэрэглээ: dotnet run -- <зургийн_зам> [гаралтын_зам]");
  Console.WriteLine("Жишээ:  dotnet run -- photo.jpg output.png");
  return;
}

string inputPath = args[0];
string outputPath = args.Length > 1 ? args[1] : "output.png";

Console.WriteLine($"Оруулах зураг: {inputPath}");

var service = new ImageProcessorService(minWidth: 512, targetSize: 512);
var result = service.ProcessImage(inputPath);

Console.WriteLine($"Статус: {result.Status}");
Console.WriteLine($"Мессеж: {result.Message}");

if (result.Status == ImageStatus.Success && result.ProcessedImage != null)
{
  using var image = SKImage.FromBitmap(result.ProcessedImage);
  using var data = image.Encode(SKEncodedImageFormat.Png, 100);
  using var stream = File.OpenWrite(outputPath);
  data.SaveTo(stream);

  Console.WriteLine($"Гаралт хадгалагдлаа: {outputPath}");
  Console.WriteLine($"Хэмжээ: {result.ProcessedImage.Width}x{result.ProcessedImage.Height}");
  result.ProcessedImage.Dispose();
}
