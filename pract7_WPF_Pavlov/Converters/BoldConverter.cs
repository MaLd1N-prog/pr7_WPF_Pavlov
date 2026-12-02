using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace pract7_WPF_Pavlov.Converters
{
    public class BoldConverter : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter,
CultureInfo culture)
        {
          
            if (value is decimal d && d > 0m)
                return FontWeights.Bold;
            
            return FontWeights.Normal;
        }
        public object ConvertBack(object value, Type targetType, object
        parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }



    }
}
