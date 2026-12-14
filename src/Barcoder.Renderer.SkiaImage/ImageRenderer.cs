using Barcoder.Renderer.SkiaImage.Internal;
using Barcoder.Renderers;
using SkiaSharp;
using System.Buffers.Binary;
using System.Text;

namespace Barcoder.Renderer.SkiaImage
{
    /// <summary>
    /// Renders 1D and 2D barcodes into raster image formats using SkiaSharp.
    /// </summary>
    public sealed class ImageRenderer : IRenderer
    {
        private readonly ImageRendererOptions _options;
        private readonly SKEncodedImageFormat _skiaFormat;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageRenderer"/> class.
        /// </summary>
        /// <param name="options">
        /// Optional rendering configuration. If <c>null</c>, default <see cref="ImageRendererOptions"/> values are used.
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <see cref="ImageRendererOptions.PixelSize"/> is less than or equal to zero,
        /// <see cref="ImageRendererOptions.BarHeightFor1DBarcode"/> is less than or equal to zero,
        /// <see cref="ImageRendererOptions.JpegQuality"/> is outside the 0–100 range,
        /// or <see cref="ImageRendererOptions.CustomMargin"/> is negative.
        /// </exception>
        /// <exception cref="NotSupportedException">
        /// Thrown when the requested <see cref="ImageRendererOptions.ImageFormat"/> is not supported.
        /// </exception>
        public ImageRenderer(ImageRendererOptions? options = null)
        {
            _options = options ?? new ImageRendererOptions();

            if (_options.PixelSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(ImageRendererOptions.PixelSize), "Value must be larger than zero");
            if (_options.BarHeightFor1DBarcode <= 0)
                throw new ArgumentOutOfRangeException(nameof(ImageRendererOptions.BarHeightFor1DBarcode), "Value must be larger than zero");
            if (_options.JpegQuality < 0 || _options.JpegQuality > 100)
                throw new ArgumentOutOfRangeException(nameof(ImageRendererOptions.JpegQuality), "Value must be a value between 0 and 100");
            if (_options.CustomMargin < 0)
                throw new ArgumentOutOfRangeException(nameof(ImageRendererOptions.CustomMargin), "Value must be zero or larger");

            _skiaFormat = _options.ImageFormat switch
            {
                ImageFormat.Bmp => SKEncodedImageFormat.Bmp,
                ImageFormat.Gif => SKEncodedImageFormat.Gif,
                ImageFormat.Jpeg => SKEncodedImageFormat.Jpeg,
                ImageFormat.Png => SKEncodedImageFormat.Png,
                ImageFormat.Webp => SKEncodedImageFormat.Webp,
                _ => throw new NotSupportedException($"Requested image format {_options.ImageFormat} is not supported for encoding")
            };

        }

        /// <summary>
        /// Renders the specified <paramref name="barcode"/> to the given <paramref name="outputStream"/>.
        /// </summary>
        /// <param name="barcode">The encoded barcode to render.</param>
        /// <param name="outputStream">The writable stream where the encoded image will be written.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="barcode"/> or <paramref name="outputStream"/> is <c>null</c>.
        /// </exception>
        /// <exception cref="NotSupportedException">
        /// Thrown when the barcode dimensions are invalid (e.g., width or height less than or equal to zero, or GIF dimensions exceeding 65,535 pixels).
        /// </exception>
        public void Render(IBarcode barcode, Stream outputStream)
        {
            barcode = barcode ?? throw new ArgumentNullException(nameof(barcode));
            outputStream = outputStream ?? throw new ArgumentNullException(nameof(outputStream));

            if (barcode.Bounds.X <= 0) throw new NotSupportedException("X value must be larger than zero");

            if (barcode.Bounds.Y == 1)
                Render1D(barcode, outputStream);
            else if (barcode.Bounds.Y > 1)
                Render2D(barcode, outputStream);
            else
                throw new NotSupportedException($"Y value of {barcode.Bounds.Y} is invalid");
        }

        private void Render1D(IBarcode barcode, Stream outputStream)
        {
            int margin = _options.CustomMargin ?? barcode.Margin;
            int width = (barcode.Bounds.X + 2 * margin) * _options.PixelSize;
            int height = (_options.BarHeightFor1DBarcode + 2 * margin) * _options.PixelSize;

            using var bitmap = new SKBitmap(width, height, SKImageInfo.PlatformColorType, SKAlphaType.Opaque);
            using var canvas = new SKCanvas(bitmap);
            using var paint = new SKPaint { Color = SKColors.Black, Style = SKPaintStyle.Fill };

            canvas.Clear(SKColors.White);

            for (int x = 0; x < barcode.Bounds.X; x++)
            {
                if (!barcode.At(x, 0))
                    continue;

                float rectX = (margin + x) * _options.PixelSize;
                float rectY = margin * _options.PixelSize;
                float rectWidth = _options.PixelSize;
                float rectHeight = _options.BarHeightFor1DBarcode * _options.PixelSize;

                canvas.DrawRect(rectX, rectY, rectWidth, rectHeight, paint);
            }

            if (_options.IncludeEanContentAsText && barcode.IsEanBarcode())
                EanContentRenderer.Render(bitmap, barcode, margin, fontFamily: _options.EanFontFamily, scale: _options.PixelSize);

            EncodeAndWrite(bitmap, outputStream);
        }

        private void Render2D(IBarcode barcode, Stream outputStream)
        {
            int margin = _options.CustomMargin ?? barcode.Margin;
            int width = (barcode.Bounds.X + 2 * margin) * _options.PixelSize;
            int height = (barcode.Bounds.Y + 2 * margin) * _options.PixelSize;

            using var bitmap = new SKBitmap(width, height, SKImageInfo.PlatformColorType, SKAlphaType.Opaque);
            using var canvas = new SKCanvas(bitmap);
            using var paint = new SKPaint { Color = SKColors.Black, Style = SKPaintStyle.Fill };

            canvas.Clear(SKColors.White);

            for (int y = 0; y < barcode.Bounds.Y; y++)
            {
                for (int x = 0; x < barcode.Bounds.X; x++)
                {
                    if (!barcode.At(x, y))
                        continue;

                    float rectX = (margin + x) * _options.PixelSize;
                    float rectY = (margin + y) * _options.PixelSize;
                    float rectSize = _options.PixelSize;

                    canvas.DrawRect(rectX, rectY, rectSize, rectSize, paint);
                }
            }

            EncodeAndWrite(bitmap, outputStream);
        }

        private void EncodeAndWrite(SKBitmap bitmap, Stream outputStream)
        {
            switch (_skiaFormat)
            {
                case SKEncodedImageFormat.Bmp:
                    SaveAsBmp(bitmap, outputStream);
                    return;

                case SKEncodedImageFormat.Gif:
                    SaveAsGif(bitmap, outputStream);
                    return;

                default:
                    EncodeWithSkia(bitmap, outputStream);
                    return;
            }
        }

        private void EncodeWithSkia(SKBitmap bitmap, Stream outputStream)
        {
            using var image = SKImage.FromBitmap(bitmap);
            using var data = image.Encode(_skiaFormat, _options.JpegQuality)
                ?? throw new NotSupportedException($"Requested image format {_skiaFormat} is not supported for encoding.");

            data.SaveTo(outputStream);
        }

        private static void SaveAsBmp(SKBitmap bitmap, Stream outputStream)
        {
            SKBitmap source = bitmap;
            SKBitmap? converted = null;

            if (bitmap.ColorType != SKColorType.Bgra8888)
            {
                converted = new SKBitmap(bitmap.Width, bitmap.Height, SKColorType.Bgra8888, SKAlphaType.Opaque);
                if (!bitmap.CopyTo(converted, SKColorType.Bgra8888))
                    throw new InvalidOperationException("Failed to convert bitmap to BGRA8888.");
                source = converted;
            }

            try
            {
                int width = source.Width;
                int height = source.Height;
                int rowStride = width * 4;
                int pixelDataSize = rowStride * height;
                int fileSize = 54 + pixelDataSize;

                Span<byte> header = stackalloc byte[54];
                header.Clear();

                // BITMAPFILEHEADER (14 byte)
                header[0] = (byte)'B';
                header[1] = (byte)'M';
                BinaryPrimitives.WriteInt32LittleEndian(header.Slice(2, 4), fileSize);
                BinaryPrimitives.WriteInt32LittleEndian(header.Slice(10, 4), 54);

                // BITMAPINFOHEADER (40 byte)
                BinaryPrimitives.WriteInt32LittleEndian(header.Slice(14, 4), 40);
                BinaryPrimitives.WriteInt32LittleEndian(header.Slice(18, 4), width);
                BinaryPrimitives.WriteInt32LittleEndian(header.Slice(22, 4), -height); // top-down
                BinaryPrimitives.WriteInt16LittleEndian(header.Slice(26, 2), 1);
                BinaryPrimitives.WriteInt16LittleEndian(header.Slice(28, 2), 32);

                // offset 30 (BI_RGB = 0) thanks to header.Clear()
                BinaryPrimitives.WriteInt32LittleEndian(header.Slice(34, 4), pixelDataSize);

                ReadOnlySpan<byte> pixelSpan = source.GetPixelSpan();

                #if NETSTANDARD2_0
                    outputStream.Write(header.ToArray(), 0, header.Length);
                    outputStream.Write(pixelSpan.ToArray(), 0, pixelSpan.Length);
                #else
                    outputStream.Write(header);
                    outputStream.Write(pixelSpan);
                #endif
            }
            finally
            {
                converted?.Dispose();
            }
        }

        private static void SaveAsGif(SKBitmap bitmap, Stream outputStream)
        {
            if (bitmap.Width > ushort.MaxValue || bitmap.Height > ushort.MaxValue)
                throw new NotSupportedException("GIF dimensions cannot exceed 65535 pixels.");

            SKBitmap source = bitmap;
            SKBitmap? converted = null;

            if (bitmap.ColorType != SKColorType.Rgba8888)
            {
                converted = new SKBitmap(bitmap.Width, bitmap.Height, SKColorType.Rgba8888, SKAlphaType.Opaque);
                if (!bitmap.CopyTo(converted, SKColorType.Rgba8888))
                    throw new InvalidOperationException("Failed to convert bitmap to RGBA8888.");
                source = converted;
            }

            try
            {
                int width = source.Width;
                int height = source.Height;
                int totalPixels = width * height;
                ReadOnlySpan<byte> rawPixels = source.GetPixelSpan();

                // Build a palette of up to 256 colors (mapping to nearest colors if exceeded)
                var palette = new List<uint>(256);
                var colorToIndex = new Dictionary<uint, byte>(256);
                byte[] indices = new byte[totalPixels];

                for (int i = 0; i < totalPixels; i++)
                {
                    int p = i * 4;
                    byte r = rawPixels[p];
                    byte g = rawPixels[p + 1];
                    byte b = rawPixels[p + 2];
                    uint key = (uint)((r << 16) | (g << 8) | b);

                    if (!colorToIndex.TryGetValue(key, out byte idx))
                    {
                        if (palette.Count < 256)
                        {
                            idx = (byte)palette.Count;
                            palette.Add(key);
                            colorToIndex[key] = idx;
                        }
                        else
                        {
                            idx = FindNearestPaletteIndex(palette, r, g, b);
                        }
                    }

                    indices[i] = idx;
                }

                // Global Color Table size: power of 2, from 2 entries (1-bit) up to 256 (8-bit)
                int colorCount = Math.Max(2, palette.Count);
                int gctBits = 1;
                while ((1 << gctBits) < colorCount)
                    gctBits++;
                int gctEntries = 1 << gctBits;

                int minCodeSize = Math.Max(2, gctBits);
                int clearCode = 1 << minCodeSize;
                int eoiCode = clearCode + 1;
                int codeSize = minCodeSize + 1;

                // Limit codes before emitting ClearCode (prevents LZW dictionary overflow)
                int maxTableEntries = 4094;
                int nextCode = eoiCode + 1;

                using var writer = new BinaryWriter(outputStream, Encoding.ASCII, leaveOpen: true);

                // GIF89a Header
                writer.Write(Encoding.ASCII.GetBytes("GIF89a"));

                // Logical Screen Descriptor
                writer.Write((ushort)width);
                writer.Write((ushort)height);
                byte packed = (byte)(0x80 | ((gctBits - 1) << 4) | (gctBits - 1));
                writer.Write(packed);
                writer.Write((byte)0); // Background color index
                writer.Write((byte)0); // Pixel aspect ratio

                // Global Color Table
                for (int i = 0; i < gctEntries; i++)
                {
                    if (i < palette.Count)
                    {
                        uint c = palette[i];
                        writer.Write((byte)((c >> 16) & 0xFF));
                        writer.Write((byte)((c >> 8) & 0xFF));
                        writer.Write((byte)(c & 0xFF));
                    }
                    else
                    {
                        writer.Write((byte)0);
                        writer.Write((byte)0);
                        writer.Write((byte)0);
                    }
                }

                // Image Descriptor
                writer.Write((byte)0x2C);
                writer.Write((ushort)0);
                writer.Write((ushort)0);
                writer.Write((ushort)width);
                writer.Write((ushort)height);
                writer.Write((byte)0x00);

                // LZW Minimum Code Size
                writer.Write((byte)minCodeSize);

                using (LzwBitWriter bitWriter = new())
                {
                    bitWriter.WriteBits(clearCode, codeSize);

                    for (int i = 0; i < totalPixels; i++)
                    {
                        bitWriter.WriteBits(indices[i], codeSize);
                        nextCode++;

                        int maxCodeForCurrentSize = (1 << codeSize) - 1;
                        if (nextCode > maxCodeForCurrentSize)
                        {
                            if (codeSize < 12 && nextCode <= maxTableEntries)
                            {
                                codeSize++;
                            }
                            else
                            {
                                bitWriter.WriteBits(clearCode, codeSize);
                                codeSize = minCodeSize + 1;
                                nextCode = eoiCode + 1;
                            }
                        }
                    }

                    bitWriter.WriteBits(eoiCode, codeSize);
                    byte[] lzwData = bitWriter.ToArray();

                    int offset = 0;
                    while (offset < lzwData.Length)
                    {
                        int blockLen = Math.Min(255, lzwData.Length - offset);
                        writer.Write((byte)blockLen);
                        writer.Write(lzwData, offset, blockLen);
                        offset += blockLen;
                    }
                }

                writer.Write((byte)0x00); // Block terminator
                writer.Write((byte)0x3B); // GIF trailer
                writer.Flush();
            }
            finally
            {
                converted?.Dispose();
            }
        }

        private static byte FindNearestPaletteIndex(List<uint> palette, byte r, byte g, byte b)
        {
            byte bestIdx = 0;
            int bestDist = int.MaxValue;

            for (int i = 0; i < palette.Count; i++)
            {
                uint c = palette[i];
                int dr = r - (int)((c >> 16) & 0xFF);
                int dg = g - (int)((c >> 8) & 0xFF);
                int db = b - (int)(c & 0xFF);
                int dist = dr * dr + dg * dg + db * db;
                if (dist < bestDist)
                {
                    bestDist = dist;
                    bestIdx = (byte)i;
                }
            }

            return bestIdx;
        }
    }
}