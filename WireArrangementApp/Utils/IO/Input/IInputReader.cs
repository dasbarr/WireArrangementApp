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

namespace WireArrangementApp.Utils.IO.Input;

/// <summary>
/// Common interface for all input readers used by the application.
/// </summary>
public interface IInputReader
{
    /// <summary>
    /// Reads the input data using the provided stream reader.
    /// </summary>
    /// <param name="source">Input data will be read using that stream reader.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Input reading result object.</returns>
    public Task<InputReadResult> ReadAsync(StreamReader source, CancellationToken cancellationToken);
}
