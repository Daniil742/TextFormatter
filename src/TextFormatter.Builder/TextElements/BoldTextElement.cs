using System.Text;
using TextFormatter.Builder.Contracts;
using TextFormatter.Builder.Formats;

namespace TextFormatter.Builder.TextElements;

internal class BoldTextElement(string text) : ITextElement
{
    private readonly string _text = text;

    public void AppendAsMarkdown(StringBuilder sb)
    {
        sb.Append($"**{_text}**");
        sb.AppendFormat(new BoldFormat(), _text);
    }
}
