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
using WireArrangementApp.Resources.Localization;
using WireArrangementApp.Models.Logging;

namespace WireArrangementApp.Converters;

/// <summary>
/// Converts LogEntry to the formatted string.
/// </summary>
[ValueConversion(typeof(LogEntryType), typeof(string))]
class LogEntryToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null)
            return string.Empty;

        if (value is not LogEntry logEntry)
            throw new ArgumentException($"value should have {typeof(LogEntry).Name} type", nameof(value));

        // add prefix for some specific log entry types.
        var prefix = logEntry.EntryType switch {
            LogEntryType.Error => Localization.LogErrorPrefix,
            LogEntryType.Warning => Localization.LogWarningPrefix,
            _ => string.Empty
        };

        return $"[{logEntry.Timestamp:HH:mm:ss}] {prefix}{logEntry.Message}";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // backward conversion is not supported
        throw new NotImplementedException();
    }
}
