/*******************************************************************************
Wire Arrangement App - app for the calculation of a wire arrangement within a cable

Copyright (c) 2025 Vitaly Shinkarenko

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program.  If not, see <http://www.gnu.org/licenses/>.
*******************************************************************************/

using System.Globalization;
using System.Windows.Data;

namespace WireArrangementApp.Converters;

/// <summary>
/// Converts the number of decimal places to the corresponding number format string.
/// </summary>
[ValueConversion(typeof(uint), typeof(string))]
public class NumDecimalPlacesToStringFormatConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => $"{{}}{{0:N{(uint)value}}}";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // backward conversion is not supported
        throw new NotImplementedException();
    }
}
