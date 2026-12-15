using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using wikd.Routing;

namespace wikd.Rendering
{
    public class MarkdownFileRenderingHandler : IRenderingHandler
    {
        private readonly MarkdownPipeline _pipeline;

        public MarkdownFileRenderingHandler(MarkdownPipeline pipeline)
        {
            _pipeline = pipeline;
        }

        public string[] SupportedFileExtensions => [".md"];

        public async Task<string> HandleAsync(Route input)
        {
            var content = await File.ReadAllTextAsync(input.Path);
            var document = Markdig.Markdown.Parse(content, _pipeline);

            document = RewriteImages(input, document);

            return document.ToHtml(_pipeline);
        }

        private static MarkdownDocument RewriteImages(Route input, MarkdownDocument document)
        {
            foreach (var image in document.Descendants<LinkInline>().Where(l => l.IsImage))
            {
                if (string.IsNullOrWhiteSpace(image.Url)) continue;

                var imagePath = ResolvePath(input.Parent!.Path, image.Url);

                if (!File.Exists(imagePath)) continue;

                var ext = Path.GetExtension(imagePath);
                var bytes = File.ReadAllBytes(imagePath);
                var inline = Convert.ToBase64String(bytes);

                // TODO: cf Svg and image file renderer as well 
                // a map of mimetype and file extensions may be approps
                var mime = ext.Equals(".svg", StringComparison.OrdinalIgnoreCase) ? "svg+xml" : ext[1..];
                var url = $"data:image/{mime};base64,{inline}";

                image.Url = url;
            }

            return document;
        }

        // TODO: DRY: router.cs
        private static string ResolvePath(string root, string relative)
        {
            // make relative
            if (relative.StartsWith('/')) relative = relative[1..];

            relative = Uri.UnescapeDataString(relative);
            relative = relative.Replace('/', Path.DirectorySeparatorChar);

            return Path.Combine(root, relative);
        }
    }
}