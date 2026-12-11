namespace Barcoder.Renderer.SkiaImage
{
    /// <summary>
    /// Configuration options for <see cref="ImageRenderer"/>.
    /// </summary>
    public sealed class ImageRendererOptions
    {
        /// <summary>
        /// Gets or sets the scale factor in pixels for each barcode module or bar.
        /// Defaults to <c>10</c>. Must be greater than zero.
        /// </summary>
        public int PixelSize { get; init; } = 10;

        /// <summary>
        /// Gets or sets the height of 1D barcode bars in unscaled units (multiplied by <see cref="PixelSize"/>).
        /// Defaults to <c>40</c>. Must be greater than zero.
        /// </summary>
        public int BarHeightFor1DBarcode { get; init; } = 40;

        /// <summary>
        /// Gets or sets the output image format.
        /// Defaults to <see cref="ImageFormat.Png"/>.
        /// </summary>
        public ImageFormat ImageFormat { get; init; } = ImageFormat.Png;

        /// <summary>
        /// Gets or sets the compression quality used when encoding JPEG or WebP images (0 to 100).
        /// Defaults to <c>75</c>.
        /// </summary>
        public int JpegQuality { get; init; } = 75;

        /// <summary>
        /// Gets or sets a value indicating whether human-readable text should be rendered below EAN-8 and EAN-13 barcodes.
        /// Defaults to <c>false</c>.
        /// </summary>
        public bool IncludeEanContentAsText { get; set; } = false;

        /// <summary>
        /// Gets or sets the font family name used when <see cref="IncludeEanContentAsText"/> is enabled.
        /// Defaults to <c>"Arial"</c>.
        /// </summary>
        public string EanFontFamily { get; set; } = "Arial";

        /// <summary>
        /// Gets or sets an optional custom quiet-zone margin (in barcode modules) that overrides the barcode's default margin.
        /// Defaults to <c>null</c> (uses the barcode's built-in margin). Must be zero or greater when specified.
        /// </summary>
        public int? CustomMargin { get; init; } = null;
    }
}
