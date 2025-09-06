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

using WireArrangementApp.Models.OutputData;
using WireArrangementApp.Resources.Localization;

namespace WireArrangementApp.Models.WireArrangementSolvers.NearCenter;

/// <summary>
/// Same as fast solver, but checks all pairs of already placed wires to find a better place for a new wire (so wires in the pair are not necessary
/// touching each other in that case).
/// </summary>
public class NearCenterDenseSolver : NearCenterFastSolver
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
    public override string ShortDesc => Localization.SolverNearCenterDenseDesc;
    /// <inheritdoc />
    public override string Tooltip => Localization.SolverNearCenterDenseTooltip;

    //-------------------------------------------------------------
    // Commands
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Events
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Public methods
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Protected methods
    //-------------------------------------------------------------

    /// <inheritdoc />
    protected override void AddNewWirePairs(WirePair sourcePair, WireOutputDesc wire)
    {
        // add the same pairs like in the fast version (we know that wire touches the wires in the source pair)
        base.AddNewWirePairs(sourcePair, wire);

        // add pairs with all other processed wires
        foreach (var alreadyProcessedWire in _resultCable.Wires)
        {
            if (alreadyProcessedWire == sourcePair.Wire1 || alreadyProcessedWire == sourcePair.Wire2)
                continue; // already added

            _wirePairs.Add(new(alreadyProcessedWire, wire, false)); // we don't know for sure if a wire is touching the already processing one or not
        }
    }

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------
}
