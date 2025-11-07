using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextFormatter.Builder.Formats;

internal class BoldFormat : IFormatProvider, ICustomFormatter
{
    public object? GetFormat(Type formatType)
    {
        if (formatType == typeof(ICustomFormatter))
            return this;


        return Thread.CurrentThread.CurrentCulture.GetFormat(formatType);
    }

    public string Format(string format, Object arg, IFormatProvider formatProvider)
    {
        string s;

        IFormattable formattable = arg as IFormattable;

        if (formattable == null)
            s = arg.ToString();
        else
            s = formattable.ToString(format, formatProvider);

        return $"**{s}**";
    }
}
