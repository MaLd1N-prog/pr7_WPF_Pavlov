using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows.Data;
using System.Windows;

namespace pract7_WPF_Pavlov.Converters
{
    public class ConverterPerc : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
CultureInfo culture)
        {
            
            if (value == null)
            {
                return string.Empty;
            }
            if (value is decimal d)
                return (d * 100m).ToString("0.##", culture);

            if (decimal.TryParse(value.ToString(), NumberStyles.Float, culture, out decimal result))
                return (result * 100m).ToString("0.##", culture);

            return string.Empty;
       
        }
        public object ConvertBack(object value, Type targetType, object
        parameter, CultureInfo culture)
        {


            if (value == null)
            {
                return 0m;
            }

            string s = value.ToString().Trim();
            if (string.IsNullOrEmpty(s))
                return 0m;

            if (decimal.TryParse(s, NumberStyles.Float, culture, out decimal percent))
                return percent / 100m;

            return 0m;

        }
    }
}
