using System.Text.RegularExpressions;
using wikd.Routing;

namespace wikd.Rendering
{
    public partial class SvgFileRenderingHandler : IRenderingHandler
    {
        [GeneratedRegex(@"<\?xml.*?\?>|<!DOCTYPE.*?>", RegexOptions.Singleline)]
        private static partial Regex PrologRegex();

        public string[] SupportedFileExtensions => [".svg"];

        public async Task<string> HandleAsync(Route input)
        {
            var file = (FileRoute)input;
            var svg = await File.ReadAllTextAsync(file.Path);

            return PrologRegex().Replace(svg, "").Trim();
        }
    }
}