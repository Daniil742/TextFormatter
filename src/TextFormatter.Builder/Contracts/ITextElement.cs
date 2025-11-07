using System.Text;

namespace TextFormatter.Builder.Contracts;

internal interface ITextElement
{
    //void AppendAsPlainText(StringBuilder sb);
    void AppendAsMarkdown(StringBuilder sb);
    //void AppendAsHtml(StringBuilder sb, string? classPrefix);
}
