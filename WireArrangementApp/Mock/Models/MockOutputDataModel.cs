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
using System.Windows;
using WireArrangementApp.Models.InputData;
using WireArrangementApp.Models.OutputData;

namespace WireArrangementApp.Mock.Models;

/// <summary>
/// Mock version of the output data model. Sets the predefined cable and ignores the writing out file request.
/// </summary>
public class MockOutputDataModel : IOutputDataModel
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

    public MockOutputDataModel()
    {
        var testCable = new CableOutputDesc
        {
            Center = new Vector(3, 0),
            Radius = 6
        };
        testCable.Wires.AddRange([
            new(new WireInputDesc(0, 3)) { Center = new Vector(0, 0) },
            new(new WireInputDesc(1, 2)) { Center = new Vector(5, 0) },
            new(new WireInputDesc(2, 1)) { Center = new Vector(8, 0) }
        ]);
        testCable.MoveToOrigin();

        CableOutput.Value = testCable;
    }

    //-------------------------------------------------------------
    // Variables
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Properties
    //-------------------------------------------------------------

    /// <inheritdoc />
    public ReactiveProperty<CableOutputDesc> CableOutput { get; } = new();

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
    public Task<bool> WriteToFileAsync(string outputFilePath, CancellationToken cancellationToken)
    {
        return Task.FromResult(true);
    }

    //-------------------------------------------------------------
    // Protected methods
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------
}
