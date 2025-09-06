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

using R3;

namespace WireArrangementApp.Models.OutputData;

/// <summary>
/// Base interface for all output data models.
/// </summary>
public interface IOutputDataModel
{
    /// <summary>
    /// Calculated output cable data.
    /// </summary>
    ReactiveProperty<CableOutputDesc> CableOutput { get; }

    /// <summary>
    /// Writes the cable output data to the file.
    /// </summary>
    /// <param name="outputFilePath">Path to the output file. That file will be replaced if it already exists.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the output file was written successfully, false otherwise.</returns>
    Task<bool> WriteToFileAsync(string outputFilePath, CancellationToken cancellationToken);
}
