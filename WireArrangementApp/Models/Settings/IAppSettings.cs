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

using System.ComponentModel;

namespace WireArrangementApp.Models.Settings;

/// <summary>
/// Interface for readonly application settings access.
/// </summary>
public interface IAppSettings : INotifyPropertyChanged
{
    /// <summary>
    /// Measurement unit used by the application.
    /// </summary>
    MeasurementUnit MeasurementUnit { get; }

    /// <summary>
    /// Number of decimal spaces in the string representation of the number in the app output.
    /// </summary>
    uint NumOutputDecimalPlaces { get; }

    /// <summary>
    /// Cable property that will be used for the output.
    /// </summary>
    EntityProperty OutputCableProperty { get; }
}
