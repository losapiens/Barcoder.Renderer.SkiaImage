# Barcoder.Renderer.SkiaImage

A lightweight, cross-platform **SkiaSharp** image renderer for [Barcoder](https://github.com/huysentruitw/barcoder) supporting 1D and 2D barcodes with zero external dependencies beyond `SkiaSharp`.

## Features

- **Broad Framework Compatibility**: Multi-targeted for `.NET Standard 2.0` (compatible with `.NET Framework 4.6.2+`, `.NET Core 2.0+`, `.NET 5/6/7`) and `.NET 8+` (`net8.0`, `net9.0`, `net10.0`).
- **1D & 2D Barcode Support**: Renders all barcode types supported by `Barcoder` (Code 128, EAN-8, EAN-13, QR Code, DataMatrix, PDF417, Aztec, etc.).
- **Multiple Image Formats**: Native encoding for **PNG**, **JPEG**, and **WebP** via SkiaSharp, plus built-in self-contained encoders for **BMP** and **GIF**.
- **EAN Human-Readable Text**: Optional text rendering below EAN-8 and EAN-13 barcodes with customizable font family.
- **Customizable Layout**: Control pixel scale, 1D bar height, custom quiet-zone margins, and JPEG compression quality.
- **Cross-Platform**: Works seamlessly on Windows, Linux, macOS, Docker containers, and mobile platforms supported by SkiaSharp.

## Installation

Install via the .NET CLI:

```bash
dotnet add package Barcoder.Renderer.SkiaImage
```

Or via the NuGet Package Manager:

```powershell
Install-Package Barcoder.Renderer.SkiaImage
```

> **Linux / Docker Note:** When running on Linux, make sure to reference the appropriate native SkiaSharp assets package (e.g., `SkiaSharp.NativeAssets.Linux.NoDependencies` or `SkiaSharp.NativeAssets.Linux`).

## Quick Start

### Basic Usage (Default PNG)

```csharp
using Barcoder.Code128;
using Barcoder.Renderer.SkiaImage;

// 1. Encode the barcode
var barcode = Code128Encoder.Encode("1234567890");

// 2. Render to a stream (defaults to PNG)
var renderer = new ImageRenderer();
using var stream = File.OpenWrite("barcode.png");
renderer.Render(barcode, stream);
```

### Customizing Options (QR Code, JPEG, Custom Margin)

```csharp
using Barcoder.Qr;
using Barcoder.Renderer.SkiaImage;

var barcode = QrEncoder.Encode("https://example.com", ErrorCorrectionLevel.M, Encoding.Auto);

var options = new ImageRendererOptions
{
    ImageFormat = ImageFormat.Jpeg,
    JpegQuality = 90,
    PixelSize = 8,
    CustomMargin = 2
};

var renderer = new ImageRenderer(options);
using var stream = File.OpenWrite("qrcode.jpg");
renderer.Render(barcode, stream);
```

### EAN-13 with Human-Readable Text

```csharp
using Barcoder.Ean;
using Barcoder.Renderer.SkiaImage;

var barcode = EanEncoder.Encode("5901234123457");

var options = new ImageRendererOptions
{
    ImageFormat = ImageFormat.Png,
    PixelSize = 4,
    BarHeightFor1DBarcode = 50,
    IncludeEanContentAsText = true,
    EanFontFamily = "Arial"
};

var renderer = new ImageRenderer(options);
using var stream = File.OpenWrite("ean13.png");
renderer.Render(barcode, stream);
```

## Configuration Options

`ImageRendererOptions` provides the following settings:

| Property | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `PixelSize` | `int` | `10` | Scale factor in pixels for each barcode module/bar. Must be `> 0`. |
| `BarHeightFor1DBarcode` | `int` | `40` | Height of 1D barcode bars (in unscaled units, multiplied by `PixelSize`). Must be `> 0`. |
| `ImageFormat` | `ImageFormat` | `ImageFormat.Png` | Output image format (`Png`, `Jpeg`, `Webp`, `Bmp`, `Gif`). |
| `JpegQuality` | `int` | `75` | Compression quality for JPEG/WebP (`0` to `100`). |
| `IncludeEanContentAsText` | `bool` | `false` | Renders the human-readable digits below EAN-8 and EAN-13 barcodes. |
| `EanFontFamily` | `string` | `"Arial"` | Font family used when `IncludeEanContentAsText` is enabled. |
| `CustomMargin` | `int?` | `null` | Overrides the barcode's default quiet-zone margin (in modules). Must be `>= 0`. |

## Supported Image Formats

- `ImageFormat.Png`
- `ImageFormat.Jpeg`
- `ImageFormat.Webp`
- `ImageFormat.Bmp`
- `ImageFormat.Gif`

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
