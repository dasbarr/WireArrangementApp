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

using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Windows.Data;
using WireArrangementApp.Utils;

namespace WireArrangementApp.Converters;

/// <summary>
/// Converts enum value to the 'Name' part of the DisplayAttribute associated with that enum value.
/// </summary>
[ValueConversion(typeof(Enum), typeof(string))]
public class EnumValueToDisplayNameConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is Enum enumValue
            ? enumValue.GetAttributeOfType<DisplayAttribute>()?.Name ?? enumValue.ToString()
            : value.ToString();
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // backward conversion is not supported
        throw new NotSupportedException();
    }
}
