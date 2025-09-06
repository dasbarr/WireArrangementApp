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

namespace WireArrangementApp.Models.InputData;

/// <summary>
/// Base interface for all input data models.
/// </summary>
public interface IInputDataModel
{
    /// <summary>
    /// A list of wires user used as an input for the cable calculation.
    /// </summary>
    ReadOnlyReactiveProperty<IReadOnlyList<WireInputDesc>> WireInputData { get; }

    /// <summary>
    /// Loads the wires data.
    /// </summary>
    /// <param name="inputFilePath">Path to the file that contains wires input data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if data was loaded correctly, false otherwise.</returns>
    public Task<bool> LoadDataAsync(string inputFilePath, CancellationToken cancellationToken);
}
