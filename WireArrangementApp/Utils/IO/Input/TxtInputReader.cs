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
using System.IO;
using WireArrangementApp.Models.InputData;
using WireArrangementApp.Resources.Localization;

namespace WireArrangementApp.Utils.IO.Input;

/// <summary>
/// Input reader that treats the input data stream as txt file contents.
/// </summary>
public class TxtInputReader : IInputReader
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

    public async Task<InputReadResult> ReadAsync(StreamReader source, CancellationToken cancellationToken)
    {
        var wires = new List<WireInputDesc>();

        var lineNumber = 0;
        var wireIndex = 0U;
        while (!source.EndOfStream)
        {
            lineNumber++;
            var line = await source.ReadLineAsync(cancellationToken);

            // get rid of unnecessary spaces
            line = line.Trim();
            // ignore empty and comment lines
            if (string.IsNullOrWhiteSpace(line) || line[0] == '#')
                continue;

            // make sure that decimal separator is '.' during the radius value parsing
            if (!double.TryParse(line, CultureInfo.InvariantCulture, out var wireRadius))
            {
                var error = string.Format(Localization.ErrorInputReadingWireRadius, lineNumber);
                return new(error);
            }

            wires.Add(new(wireIndex++, wireRadius));
        }

        return new(wires);
    }

    //-------------------------------------------------------------
    // Protected methods
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------
}
