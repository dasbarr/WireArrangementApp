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

using System.IO;
using WireArrangementApp.Models.OutputData;

namespace WireArrangementApp.Utils.IO.Output;

/// <summary>
/// Common interface for all output writers used by the application.
/// </summary>
public interface IOutputWriter
{
    /// <summary>
    /// Writes the output data using the provided stream writer.
    /// </summary>
    /// <param name="cableOutput">Output data to be written.</param>
    /// <param name="target">Output data will be written using that stream writer.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if output data was written successfully, false otherwise.</returns>
    public Task<bool> WriteAsync(CableOutputDesc cableOutput, StreamWriter target, CancellationToken cancellationToken);
}
