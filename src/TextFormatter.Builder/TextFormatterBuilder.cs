using System.Text;
using TextFormatter.Builder.Contracts;
using TextFormatter.Builder.TextElements;

namespace TextFormatter.Builder;

internal class TextFormatterBuilder
{
    private readonly List<ITextElement> _elements = [];

    public TextFormatterBuilder AddBold(string text)
    {
        _elements.Add(new BoldTextElement(text));

        return this;
    }

    public string AsMarkdown()
    {
        var sb = new StringBuilder();

        foreach (var element in _elements)
            element.AppendAsMarkdown(sb);

        return sb.ToString();
    }
}
