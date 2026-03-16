using SkiaSharp;

namespace ImageProcessor.Library;

// Зургийн статус
public enum ImageStatus
{
  Success,
  TooSmall,
  FileNotFound,
  InvalidImage
}

// Зургийн боловсруулалтын үр дүн
public class ImageProcessingResult
{
  public ImageStatus Status { get; set; }
  public string Message { get; set; } = string.Empty;
  public SKBitmap? ProcessedImage { get; set; }
}
