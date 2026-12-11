using SkiaSharp;

namespace Barcoder.Renderer.SkiaImage.Internal
{
    internal static class EanContentRenderer
    {
        private const int UnscaledFontSize = 9;
        private const int ContentMargin = 9;
        private const int ContentVerticalOffset = 0;

        public static void Render(SKBitmap bitmap, IBarcode barcode, int margin,string fontFamily, int scale)
        {
            // Create the native Typeface and SKFont objects to define text size and style
            using var typeface = SKTypeface.FromFamilyName(fontFamily, SKFontStyle.Normal) ?? SKTypeface.Default;
            using var font = new SKFont(typeface, UnscaledFontSize * scale);

            switch (barcode.Metadata.CodeKind)
            {
                case BarcodeType.EAN8:
                    RenderContentForEan8(bitmap, barcode.Content, font, margin, scale);
                    break;
                case BarcodeType.EAN13:
                    RenderContentForEan13(bitmap, barcode.Content, font, margin, scale);
                    break;
            }
        }

        private static void RenderContentForEan8(SKBitmap bitmap, string content, SKFont font, int margin, int scale)
        {
            int ApplyScale(int value) => value * scale;

            using var canvas = new SKCanvas(bitmap);

            RenderWhiteRect(canvas, ApplyScale(margin + 3), bitmap.Height - ApplyScale(margin + ContentMargin), ApplyScale(29), ApplyScale(ContentMargin));
            RenderWhiteRect(canvas, ApplyScale(margin + 35), bitmap.Height - ApplyScale(margin + ContentMargin), ApplyScale(29), ApplyScale(ContentMargin));

            float textTop = bitmap.Height - (margin + ContentMargin / 2.0f - ContentVerticalOffset) * scale;
            float textCenter1 = (29.0f / 2.0f + margin + 3.0f) * scale;
            float textCenter2 = (29.0f / 2.0f + margin + 35.0f) * scale;

            RenderBlackText(canvas, content.Substring(0, 4), textCenter1, textTop, font);
            RenderBlackText(canvas, content.Substring(4), textCenter2, textTop, font);
        }

        private static void RenderContentForEan13(SKBitmap bitmap, string content, SKFont font, int margin, int scale)
        {
            int ApplyScale(int value) => value * scale;

            using var canvas = new SKCanvas(bitmap);

            RenderWhiteRect(canvas, ApplyScale(margin + 3), bitmap.Height - ApplyScale(margin + ContentMargin), ApplyScale(43), ApplyScale(ContentMargin));
            RenderWhiteRect(canvas, ApplyScale(margin + 49), bitmap.Height - ApplyScale(margin + ContentMargin), ApplyScale(43), ApplyScale(ContentMargin));

            float textTop = bitmap.Height - (margin + ContentMargin / 2.0f - ContentVerticalOffset) * scale;
            float textCenter1 = (margin - 4.0f) * scale;
            float textCenter2 = (43.0f / 2.0f + margin + 3.0f) * scale;
            float textCenter3 = (43.0f / 2.0f + margin + 49.0f) * scale;

            RenderBlackText(canvas, content.Substring(0, 1), textCenter1, textTop, font);
            RenderBlackText(canvas, content.Substring(1, 6), textCenter2, textTop, font);
            RenderBlackText(canvas, content.Substring(7), textCenter3, textTop, font);
        }

        private static void RenderWhiteRect(SKCanvas canvas, int x, int y, int width, int height)
        {
            using var paint = new SKPaint
            {
                Color = SKColors.White,
                Style = SKPaintStyle.Fill
            };

            canvas.DrawRect(x, y, width, height, paint);
        }

        private static void RenderBlackText(SKCanvas canvas, string text, float x, float y, SKFont font)
        {
            using var paint = new SKPaint
            {
                Color = SKColors.Black,
                IsAntialias = true,
            };

            // Compute vertical offset to center the text precisely relative to the given 'y' coordinate.
            // FontMetrics extracts the exact proportions of the active font.
            font.GetFontMetrics(out SKFontMetrics metrics);
            float fontHeight = metrics.Descent - metrics.Ascent;
            float verticalOffset = (fontHeight / 2) - metrics.Descent;
            float correctedY = y + verticalOffset;

            // Use the modern DrawText overload with explicit horizontal alignment and separate SKFont
            canvas.DrawText(text, x, correctedY, SKTextAlign.Center, font, paint);
        }
    }
}
