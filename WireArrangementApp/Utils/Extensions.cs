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

namespace WireArrangementApp.Utils;

/// <summary>
/// Static extensions for various classes.
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Gets an attribute on an enum value.
    /// See: https://stackoverflow.com/questions/28671828/binding-to-display-name-attribute-of-enum-in-xaml
    /// </summary>
    /// <typeparam name="T">Attribute type.</typeparam>
    /// <param name="enumVal">Source enum value that have a requested attribute.</param>
    /// <returns>Attribute if it exists on the source value, default otherwise.</returns>
    public static T GetAttributeOfType<T>(this Enum sourceEnumValue) where T : System.Attribute
    {
        var type = sourceEnumValue.GetType();
        var memberInfo = type.GetMember(sourceEnumValue.ToString());
        var attributes = memberInfo[0].GetCustomAttributes(typeof(T), false);
        return (T)attributes.FirstOrDefault();
    }

    /// <summary>
    /// Converts double value to the string using a provided format and invariant culture.
    /// </summary>
    /// <param name="source">Value to convert.</param>
    /// <param name="format">Value format.</param>
    /// <returns>A string representation of the source value.</returns>
    public static string ToStringInvariant(this double source, string format) => source.ToString(format, CultureInfo.InvariantCulture);
}
