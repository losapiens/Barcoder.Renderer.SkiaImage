using Barcoder.Code128;
using Barcoder.DataMatrix;
using Barcoder.Ean;
using Barcoder.Qr;
using Barcoder.Renderers;
using FluentAssertions;
using Moq;
using SkiaSharp;
using System;
using System.IO;
using Xunit;

namespace Barcoder.Renderer.SkiaImage.Tests
{
    [Collection("GlobalTestCollection")]
    public sealed class SkiaImageRendererTests(TestOutputFixture fixture)
    {
        [Fact]
        public void Render_PassNullAsBarcode_ShouldThrowException()
        {
            // Arrange
            var renderer = new ImageRenderer();
            var stream = new MemoryStream();

            // Act
            Action action = () => renderer.Render(null, stream);

            // Assert
            action.Should().Throw<ArgumentNullException>()
                .And.ParamName.Should().Be("barcode");
        }

        [Fact]
        public void Render_PassNullAsOutputStream_ShouldThrowException()
        {
            // Arrange
            var renderer = new ImageRenderer();
            var barcodeMock = new Mock<IBarcode>();

            // Act
            Action action = () => renderer.Render(barcodeMock.Object, null);

            // Assert
            action.Should().Throw<ArgumentNullException>()
                .And.ParamName.Should().Be("outputStream");
        }

        [Fact]
        public void Render_Barcode1D()
        {
            // Arrange
            var renderer = new ImageRenderer();
            IBarcode barcode = Code128Encoder.Encode("Wikipedia");

            // Act
            byte[] data = RenderBarcodeToByteArray(renderer, barcode);

            // Assert
            data.Should().NotBeNull();
        }

        [Fact]
        public void Render_Barcode2D()
        {
            // Arrange
            var renderer = new ImageRenderer();
            IBarcode barcode = QrEncoder.Encode("Hello Unicode\nHave a nice day!", ErrorCorrectionLevel.L, Encoding.Unicode);

            // Act
            byte[] data = RenderBarcodeToByteArray(renderer, barcode);

            // Assert
            data.Should().NotBeNull();
        }

        [Fact]
        public void Render_ImageFormatBmp_ShouldRenderBmp()
        {
            // Arrange
            var renderer = new ImageRenderer(new ImageRendererOptions { ImageFormat = ImageFormat.Bmp });
            IBarcode barcode = QrEncoder.Encode("Hello", ErrorCorrectionLevel.L, Encoding.Unicode);
            using var stream = new MemoryStream();

            // Act
            renderer.Render(barcode, stream);

            // Assert
            stream.Position = 0;
            using var codec = SKCodec.Create(stream);

            // Verifichiamo che il codec sia riuscito a identificare il formato
            codec.Should().NotBeNull("Lo stream dovrebbe contenere un'immagine valida");

            // Controlliamo il formato codificato usando l'enum nativo di Skia
            codec.EncodedFormat.Should().Be(SKEncodedImageFormat.Bmp);
        }

        [Fact]
        public void Render_ImageFormatGif_ShouldRenderGif()
        {
            // Arrange
            var renderer = new ImageRenderer(new ImageRendererOptions { ImageFormat = ImageFormat.Gif });
            IBarcode barcode = QrEncoder.Encode("Hello", ErrorCorrectionLevel.L, Encoding.Unicode);
            using var stream = new MemoryStream();

            // Act
            renderer.Render(barcode, stream);

            // Assert
            stream.Position = 0;
            using var codec = SKCodec.Create(stream);

            // Verifichiamo che il codec sia riuscito a identificare il formato
            codec.Should().NotBeNull("Lo stream dovrebbe contenere un'immagine valida");

            // Controlliamo il formato codificato usando l'enum nativo di Skia
            codec.EncodedFormat.Should().Be(SKEncodedImageFormat.Gif);
        }

        [Fact]
        public void Render_ImageFormatJpeg_ShouldRenderJpeg()
        {
            // Arrange
            var renderer = new ImageRenderer(new ImageRendererOptions { ImageFormat = ImageFormat.Jpeg });
            IBarcode barcode = QrEncoder.Encode("Hello", ErrorCorrectionLevel.L, Encoding.Unicode);
            using var stream = new MemoryStream();

            // Act
            renderer.Render(barcode, stream);

            // Assert
            stream.Position = 0;
            using var codec = SKCodec.Create(stream);

            // Verifichiamo che il codec sia riuscito a identificare il formato
            codec.Should().NotBeNull("Lo stream dovrebbe contenere un'immagine valida");

            // Controlliamo il formato codificato usando l'enum nativo di Skia
            codec.EncodedFormat.Should().Be(SKEncodedImageFormat.Jpeg);
        }

        [Fact]
        public void Render_ImageFormatPng_ShouldRenderPng()
        {
            // Arrange
            var renderer = new ImageRenderer(new ImageRendererOptions { ImageFormat = ImageFormat.Png });
            IBarcode barcode = QrEncoder.Encode("Hello", ErrorCorrectionLevel.L, Encoding.Unicode);
            using var stream = new MemoryStream();

            // Act
            renderer.Render(barcode, stream);

            // Assert
            stream.Position = 0;
            using var codec = SKCodec.Create(stream);

            // Verifichiamo che il codec sia riuscito a identificare il formato
            codec.Should().NotBeNull("Lo stream dovrebbe contenere un'immagine valida");

            // Controlliamo il formato codificato usando l'enum nativo di Skia
            codec.EncodedFormat.Should().Be(SKEncodedImageFormat.Png);

        }

        private static byte[] RenderBarcodeToByteArray(IRenderer renderer, IBarcode barcode)
        {
            using var stream = new MemoryStream();
            renderer.Render(barcode, stream);
            return stream.ToArray();
        }

        [Fact]
        public void Render_Ean8_IncludeContentAsText()
        {
            var renderer = new ImageRenderer(new ImageRendererOptions { ImageFormat = ImageFormat.Png, IncludeEanContentAsText = true });
            IBarcode barcode = EanEncoder.Encode("1234567");
            string filePath = fixture.GetFilePath("ean8-test.png");
            using Stream stream = File.OpenWrite(filePath);
            renderer.Render(barcode, stream);
        }

        [Fact]
        public void Render_Ean13_IncludeContentAsText()
        {
            var renderer = new ImageRenderer(new ImageRendererOptions { ImageFormat = ImageFormat.Png, IncludeEanContentAsText = true });
            IBarcode barcode = EanEncoder.Encode("978020137962");
            string filePath = fixture.GetFilePath("ean13-test.png");
            using Stream stream = File.OpenWrite(filePath);
            renderer.Render(barcode, stream);
        }

        [Fact]
        public void Render_DataMatrix()
        {
            var renderer = new ImageRenderer(new ImageRendererOptions { ImageFormat = ImageFormat.Bmp, CustomMargin = 2 });
            IBarcode barcode = DataMatrixEncoder.Encode("#A1234567");
            string filePath = fixture.GetFilePath("dm-test.bmp");
            using Stream stream = File.OpenWrite(filePath);
            renderer.Render(barcode, stream);
        }

        [Fact]
        public void Render_QrCode()
        {
            var renderer = new ImageRenderer(new ImageRendererOptions { ImageFormat = ImageFormat.Gif, CustomMargin = 2 });
            IBarcode barcode = QrEncoder.Encode("Hello World!", ErrorCorrectionLevel.L, Encoding.Unicode);
            string filePath = fixture.GetFilePath("qr-test.gif");
            using Stream stream = File.OpenWrite(filePath);
            renderer.Render(barcode, stream);
        }
    }
}
