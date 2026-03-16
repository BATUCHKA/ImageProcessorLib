using ImageProcessor.Library;
using SkiaSharp;

namespace ImageProcessor.Tests;

[TestClass]
public class ImageProcessorServiceTests
{
  private ImageProcessorService _service = null!;

  [TestInitialize]
  public void Setup()
  {
    _service = new ImageProcessorService(minWidth: 512, targetSize: 512);
  }

  // Constructor тестүүд

  [TestMethod]
  public void Constructor_DefaultValues_ShouldSetMinWidth512AndTargetSize512()
  {
    var service = new ImageProcessorService();
    Assert.AreEqual(512, service.MinWidth);
    Assert.AreEqual(512, service.TargetSize);
  }

  [TestMethod]
  public void Constructor_CustomValues_ShouldSetCorrectly()
  {
    var service = new ImageProcessorService(minWidth: 256, targetSize: 1024);
    Assert.AreEqual(256, service.MinWidth);
    Assert.AreEqual(1024, service.TargetSize);
  }

  [TestMethod]
  public void Constructor_ZeroMinWidth_ShouldThrow()
  {
    Assert.ThrowsExactly<ArgumentException>(() => new ImageProcessorService(minWidth: 0));
  }

  [TestMethod]
  public void Constructor_NegativeMinWidth_ShouldThrow()
  {
    Assert.ThrowsExactly<ArgumentException>(() => new ImageProcessorService(minWidth: -1));
  }

  [TestMethod]
  public void Constructor_ZeroTargetSize_ShouldThrow()
  {
    Assert.ThrowsExactly<ArgumentException>(() => new ImageProcessorService(targetSize: 0));
  }

  [TestMethod]
  public void Constructor_NegativeTargetSize_ShouldThrow()
  {
    Assert.ThrowsExactly<ArgumentException>(() => new ImageProcessorService(targetSize: -5));
  }

  // ProcessImage тестүүд

  [TestMethod]
  public void ProcessImage_NullPath_ShouldThrow()
  {
    Assert.ThrowsExactly<ArgumentException>(() => _service.ProcessImage(null!));
  }

  [TestMethod]
  public void ProcessImage_EmptyPath_ShouldThrow()
  {
    Assert.ThrowsExactly<ArgumentException>(() => _service.ProcessImage(""));
  }

  [TestMethod]
  public void ProcessImage_WhitespacePath_ShouldThrow()
  {
    Assert.ThrowsExactly<ArgumentException>(() => _service.ProcessImage("   "));
  }

  [TestMethod]
  public void ProcessImage_FileNotFound_ShouldReturnFileNotFound()
  {
    var result = _service.ProcessImage("/nonexistent/path/image.png");
    Assert.AreEqual(ImageStatus.FileNotFound, result.Status);
    Assert.IsTrue(result.Message.Contains("Файл олдсонгүй"));
  }

  [TestMethod]
  public void ProcessImage_InvalidImageFile_ShouldReturnInvalidImage()
  {
    var tempFile = Path.GetTempFileName();
    try
    {
      File.WriteAllText(tempFile, "this is not an image");
      var result = _service.ProcessImage(tempFile);
      Assert.AreEqual(ImageStatus.InvalidImage, result.Status);
      Assert.IsTrue(result.Message.Contains("уншигдахгүй"));
    }
    finally
    {
      File.Delete(tempFile);
    }
  }

  [TestMethod]
  public void ProcessImage_ValidFile_ShouldReturnSuccess()
  {
    var tempFile = Path.Combine(Path.GetTempPath(), "test_valid_512x512.png");
    try
    {
      SaveTestImage(tempFile, 512, 512);
      var result = _service.ProcessImage(tempFile);
      Assert.AreEqual(ImageStatus.Success, result.Status);
      Assert.IsNotNull(result.ProcessedImage);
      Assert.AreEqual(512, result.ProcessedImage.Width);
      Assert.AreEqual(512, result.ProcessedImage.Height);
      result.ProcessedImage.Dispose();
    }
    finally
    {
      File.Delete(tempFile);
    }
  }

  // ProcessBitmap тестүүд

  [TestMethod]
  public void ProcessBitmap_Null_ShouldThrow()
  {
    Assert.ThrowsExactly<ArgumentNullException>(() => _service.ProcessBitmap(null!));
  }

  [TestMethod]
  public void ProcessBitmap_TooSmallWidth_128x512_ShouldReturnTooSmall()
  {
    using var bitmap = new SKBitmap(128, 512);
    var result = _service.ProcessBitmap(bitmap);
    Assert.AreEqual(ImageStatus.TooSmall, result.Status);
    Assert.IsTrue(result.Message.Contains("128px"));
    Assert.IsTrue(result.Message.Contains("512px"));
    Assert.IsNull(result.ProcessedImage);
  }

  [TestMethod]
  public void ProcessBitmap_TooSmallWidth_256x256_ShouldReturnTooSmall()
  {
    using var bitmap = new SKBitmap(256, 256);
    var result = _service.ProcessBitmap(bitmap);
    Assert.AreEqual(ImageStatus.TooSmall, result.Status);
  }

  [TestMethod]
  public void ProcessBitmap_512x768_ShouldCropTo512x512()
  {
    using var bitmap = new SKBitmap(512, 768);
    var result = _service.ProcessBitmap(bitmap);
    Assert.AreEqual(ImageStatus.Success, result.Status);
    Assert.IsNotNull(result.ProcessedImage);
    Assert.AreEqual(512, result.ProcessedImage.Width);
    Assert.AreEqual(512, result.ProcessedImage.Height);
    result.ProcessedImage.Dispose();
  }

  [TestMethod]
  public void ProcessBitmap_768x512_ShouldCropTo512x512()
  {
    using var bitmap = new SKBitmap(768, 512);
    var result = _service.ProcessBitmap(bitmap);
    Assert.AreEqual(ImageStatus.Success, result.Status);
    Assert.IsNotNull(result.ProcessedImage);
    Assert.AreEqual(512, result.ProcessedImage.Width);
    Assert.AreEqual(512, result.ProcessedImage.Height);
    result.ProcessedImage.Dispose();
  }

  [TestMethod]
  public void ProcessBitmap_4096x6000_ShouldResizeTo512x512()
  {
    using var bitmap = new SKBitmap(4096, 6000);
    var result = _service.ProcessBitmap(bitmap);
    Assert.AreEqual(ImageStatus.Success, result.Status);
    Assert.IsNotNull(result.ProcessedImage);
    Assert.AreEqual(512, result.ProcessedImage.Width);
    Assert.AreEqual(512, result.ProcessedImage.Height);
    result.ProcessedImage.Dispose();
  }

  [TestMethod]
  public void ProcessBitmap_512x512_ExactSize_ShouldReturnUnchanged()
  {
    using var bitmap = new SKBitmap(512, 512);
    var result = _service.ProcessBitmap(bitmap);
    Assert.AreEqual(ImageStatus.Success, result.Status);
    Assert.IsNotNull(result.ProcessedImage);
    Assert.AreEqual(512, result.ProcessedImage.Width);
    Assert.AreEqual(512, result.ProcessedImage.Height);
  }

  [TestMethod]
  public void ProcessBitmap_1024x1024_SquareLarger_ShouldResizeTo512x512()
  {
    using var bitmap = new SKBitmap(1024, 1024);
    var result = _service.ProcessBitmap(bitmap);
    Assert.AreEqual(ImageStatus.Success, result.Status);
    Assert.IsNotNull(result.ProcessedImage);
    Assert.AreEqual(512, result.ProcessedImage.Width);
    Assert.AreEqual(512, result.ProcessedImage.Height);
    result.ProcessedImage.Dispose();
  }

  [TestMethod]
  public void ProcessBitmap_600x800_NotSquare_ShouldCropAndResize()
  {
    using var bitmap = new SKBitmap(600, 800);
    var result = _service.ProcessBitmap(bitmap);
    Assert.AreEqual(ImageStatus.Success, result.Status);
    Assert.IsNotNull(result.ProcessedImage);
    Assert.AreEqual(512, result.ProcessedImage.Width);
    Assert.AreEqual(512, result.ProcessedImage.Height);
    result.ProcessedImage.Dispose();
  }

  [TestMethod]
  public void ProcessBitmap_2000x1000_WideLandscape_ShouldCropAndResize()
  {
    using var bitmap = new SKBitmap(2000, 1000);
    var result = _service.ProcessBitmap(bitmap);
    Assert.AreEqual(ImageStatus.Success, result.Status);
    Assert.IsNotNull(result.ProcessedImage);
    Assert.AreEqual(512, result.ProcessedImage.Width);
    Assert.AreEqual(512, result.ProcessedImage.Height);
    result.ProcessedImage.Dispose();
  }

  [TestMethod]
  public void ProcessBitmap_SuccessMessage_ShouldContainTargetSize()
  {
    using var bitmap = new SKBitmap(1024, 1024);
    var result = _service.ProcessBitmap(bitmap);
    Assert.IsTrue(result.Message.Contains("512x512"));
    result.ProcessedImage?.Dispose();
  }

  // Туслах метод
  private static void SaveTestImage(string path, int width, int height)
  {
    using var bitmap = new SKBitmap(width, height);
    using var canvas = new SKCanvas(bitmap);
    canvas.Clear(SKColors.Blue);
    using var image = SKImage.FromBitmap(bitmap);
    using var data = image.Encode(SKEncodedImageFormat.Png, 100);
    using var stream = File.OpenWrite(path);
    data.SaveTo(stream);
  }
}
