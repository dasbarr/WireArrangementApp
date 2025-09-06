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
using WireArrangementApp.Models.InputData;
using WireArrangementApp.Models.OutputData;

namespace WireArrangementApp.Models.WireArrangementSolvers;

/// <summary>
/// Common interface for all wire arrangement solvers.
/// </summary>
public interface IWireArrangementSolver : INotifyPropertyChanged
{
    /// <summary>
    /// If true, that solver is selected by the user and will be used for the calculation.
    /// </summary>
    public bool Selected { get; set; }

    /// <summary>
    /// Short description of the solver. Will be used during the solver selection by the user.
    /// </summary>
    public string ShortDesc { get; }
    /// <summary>
    /// That text will be displayed on the tooltip for the corresponding solver.
    /// </summary>
    public string Tooltip { get; }

    /// <summary>
    /// Calculates the wire arrangement within a cable and the radius of the result cable.
    /// </summary>
    /// <param name="wires">Data about the wires within the cable.</param>
    /// <returns>Cable description that corresponds to the input wires.</returns>
    CableOutputDesc FindCableWireArrangement(IReadOnlyList<WireInputDesc> wires);
}
