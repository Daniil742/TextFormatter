using System.Text;
using TextFormatter.Builder.Contracts;

namespace TextFormatter.Builder;

internal class TextFormatter
{
    private readonly IReadOnlyCollection<ITextElement> _elements = [];

    internal TextFormatter(IReadOnlyCollection<ITextElement> elements)
    {
        _elements = elements;
    }

    public string AsMarkdown()
    {
        var sb = new StringBuilder();
        foreach (var element in _elements)
            element.AppendAsMarkdown(sb);

        return sb.ToString();
    }
}
