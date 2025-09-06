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
using System.IO;
using System.Text;
using WireArrangementApp.Models.OutputData;
using WireArrangementApp.Models.Settings;

namespace WireArrangementApp.Utils.IO.Output;

/// <summary>
/// Output writer for writing output data using the txt file format.
/// </summary>
/// <param name="appSettings">Application settings.</param>
public class TxtOutputWriter(IAppSettings appSettings) : IOutputWriter
{
    //-------------------------------------------------------------
    // Nested
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Class constants
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Class variables
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Class methods
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Constructor/finalizer
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Variables
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Properties
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Commands
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Events
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Public methods
    //-------------------------------------------------------------

    /// <inheritdoc />
    public async Task<bool> WriteAsync(CableOutputDesc cableOutput, StreamWriter target, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(cableOutput, nameof(cableOutput));
        ArgumentNullException.ThrowIfNull(target, nameof(target));

        var measurementUnitStr = appSettings.MeasurementUnit.GetAttributeOfType<DisplayAttribute>()?.Name ?? appSettings.MeasurementUnit.ToString();
        var doubleStringFormat = $"N{appSettings.NumOutputDecimalPlaces}";

        // header
        var sb = new StringBuilder();
        sb.AppendLine("# Wire Arrangement App output file");

        // cable center
        sb.AppendLine($"# Cable center position: x ({measurementUnitStr}), y ({measurementUnitStr})");
        sb.Append(cableOutput.Center.X.ToStringInvariant(doubleStringFormat));
        sb.Append(", ");
        sb.AppendLine(cableOutput.Center.Y.ToStringInvariant(doubleStringFormat));

        if (appSettings.OutputCableProperty == EntityProperty.Diameter)
        {
            // cable diameter
            sb.AppendLine($"# Cable diameter, {measurementUnitStr}");
            sb.AppendLine(cableOutput.Diameter.ToStringInvariant(doubleStringFormat));
        }
        else
        {
            // cable radius
            sb.AppendLine($"# Cable radius, {measurementUnitStr}");
            sb.AppendLine(cableOutput.Radius.ToStringInvariant(doubleStringFormat));
        }
        // wires
        sb.AppendLine($"# Wire index, radius ({measurementUnitStr}), center x ({measurementUnitStr}), center y ({measurementUnitStr})");
        foreach (var wireOutput in cableOutput.Wires)
        {
            sb.Append($"{wireOutput.Index}, ");
            sb.Append(wireOutput.Radius.ToStringInvariant(doubleStringFormat));
            sb.Append(", ");
            sb.Append(wireOutput.Center.X.ToStringInvariant(doubleStringFormat));
            sb.Append(", ");
            sb.AppendLine(wireOutput.Center.Y.ToStringInvariant(doubleStringFormat));
        }

        await target.WriteAsync(sb, cancellationToken);

        return true;
    }

    //-------------------------------------------------------------
    // Protected methods
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------
}
