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

using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows;
using WireArrangementApp.Models.WireArrangementSolvers;
using WireArrangementApp.Models.InputData;
using WireArrangementApp.Models.OutputData;

namespace WireArrangementApp.Mock;

/// <summary>
/// Mock version of the wire arrangement solver. Returns a predefined simple cable disregarding the input data.
/// </summary>
internal partial class MockWireArrangementSolver : ObservableObject, IWireArrangementSolver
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

    /// <inheritdoc />
    public string ShortDesc => "Mock solver";
    /// <inheritdoc />
    public string Tooltip => "No tooltip";

    [ObservableProperty]
    private bool _selected;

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
    public CableOutputDesc FindCableWireArrangement(IReadOnlyList<WireInputDesc> wires)
    {
        var resultCable = new CableOutputDesc
        {
            Center = new Vector(0, 0),
            Radius = wires.Max(x => x.Radius)
        };
        foreach (var wire in wires)
        {
            resultCable.Wires.Add(
                new WireOutputDesc(wire)
                {
                    Center = new Vector(0, 0)
                }
            );
        }

        return resultCable;
    }

    //-------------------------------------------------------------
    // Protected methods
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------
}
