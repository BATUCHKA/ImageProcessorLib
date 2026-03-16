using SkiaSharp;

namespace ImageProcessor.Library;

// Зургийг 1:1 болгож тодорхой хэмжээтэй болгох service
public class ImageProcessorService
{
  public int MinWidth { get; }
  public int TargetSize { get; }

  public ImageProcessorService(int minWidth = 512, int targetSize = 512)
  {
    if (minWidth <= 0)
      throw new ArgumentException("Хамгийн бага өргөн 0-аас их байх ёстой.", nameof(minWidth));
    if (targetSize <= 0)
      throw new ArgumentException("Зорилтот хэмжээ 0-аас их байх ёстой.", nameof(targetSize));

    MinWidth = minWidth;
    TargetSize = targetSize;
  }

  // Файлаас зураг уншиж боловсруулах
  public ImageProcessingResult ProcessImage(string filePath)
  {
    if (string.IsNullOrWhiteSpace(filePath))
      throw new ArgumentException("Файлын зам хоосон байж болохгүй.", nameof(filePath));

    if (!File.Exists(filePath))
    {
      return new ImageProcessingResult
      {
        Status = ImageStatus.FileNotFound,
        Message = $"Файл олдсонгүй: {filePath}"
      };
    }

    var bitmap = SKBitmap.Decode(filePath);

    if (bitmap == null)
    {
      return new ImageProcessingResult
      {
        Status = ImageStatus.InvalidImage,
        Message = "Зургийн файл уншигдахгүй байна."
      };
    }

    return ProcessBitmap(bitmap);
  }

  // Bitmap-аас шууд боловсруулах
  public ImageProcessingResult ProcessBitmap(SKBitmap bitmap)
  {
    if (bitmap == null)
      throw new ArgumentNullException(nameof(bitmap));

    int width = bitmap.Width;
    int height = bitmap.Height;

    // хэт жижиг бол буцаана
    if (width < MinWidth)
    {
      return new ImageProcessingResult
      {
        Status = ImageStatus.TooSmall,
        Message = $"Зургийн өргөн ({width}px) хамгийн бага хэмжээ ({MinWidth}px)-ээс бага байна."
      };
    }

    SKBitmap cropped;

    if (width == height)
    {
      // аль хэдийн 1:1
      cropped = bitmap;
    }
    else
    {
      // голоос нь crop хийж 1:1 болгоно
      int side = Math.Min(width, height);
      int offsetX = (width - side) / 2;
      int offsetY = (height - side) / 2;

      cropped = new SKBitmap(side, side);
      using var canvas = new SKCanvas(cropped);
      canvas.DrawBitmap(bitmap, new SKRect(offsetX, offsetY, offsetX + side, offsetY + side),
          new SKRect(0, 0, side, side));
    }

    SKBitmap result;

    if (cropped.Width == TargetSize && cropped.Height == TargetSize)
    {
      result = cropped;
    }
    else
    {
      // хэмжээг өөрчлөх
      result = cropped.Resize(new SKImageInfo(TargetSize, TargetSize), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
      if (cropped != bitmap)
        cropped.Dispose();
    }

    return new ImageProcessingResult
    {
      Status = ImageStatus.Success,
      Message = $"Зураг амжилттай {TargetSize}x{TargetSize} болгон боловсруулагдлаа.",
      ProcessedImage = result
    };
  }
}
