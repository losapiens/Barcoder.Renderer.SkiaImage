namespace Barcoder.Renderer.SkiaImage
{
    /// <summary>
    /// Specifies the output image format supported by <see cref="ImageRenderer"/>.
    /// </summary>
    public enum ImageFormat
    {
        /// <summary>
        /// Windows Bitmap (BMP) image format.
        /// </summary>
        Bmp,

        /// <summary>
        /// Graphics Interchange Format (GIF) image format.
        /// </summary>
        Gif,

        /// <summary>
        /// Joint Photographic Experts Group (JPEG) image format.
        /// </summary>
        Jpeg,

        /// <summary>
        /// Portable Network Graphics (PNG) image format.
        /// </summary>
        Png,

        /// <summary>
        /// Google WebP image format.
        /// </summary>
        Webp
    }
}
