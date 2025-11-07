namespace TextFormatter.Builder.Contracts;

internal interface ICustomFormatter
{
    string Format(string format, Object arg, IFormatProvider formatProvider);
}
