using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public static class Ec
    {
        public static string Format(double number)
        {
            return number.ToString("0.00", CultureInfo.InvariantCulture);
        }
    }
}
