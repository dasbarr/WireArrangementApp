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

using System.Windows;
using WireArrangementApp.Models.OutputData;

namespace WireArrangementApp.Models.WireArrangementSolvers.NearCenter;

/// <summary>
/// A pair of wires used in the wire arrangement algorithm.
/// </summary>
public class WirePair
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

    public WirePair(WireOutputDesc wire1, WireOutputDesc wire2, bool touching = false)
    {
        Wire1 = wire1;
        Wire2 = wire2;
        if (touching)
        {
            // we definitely know that wires are touching each other, so calculations are not needed
            _touching = touching;
            _distanceBetweenCenters = wire1.Radius + wire2.Radius;
        }
        else
        {
            // we don't know if wires are touching each other, so make a check
            _distanceBetweenCenters = (Wire2.Center - Wire1.Center).Length;
            _distanceBetweenWires = _distanceBetweenCenters - Wire1.Radius - Wire2.Radius;
            _touching = Math.Abs(_distanceBetweenWires) <= double.Epsilon;
        }
    }

    //-------------------------------------------------------------
    // Variables
    //-------------------------------------------------------------

    /// <summary>
    /// If true, wires have exactly one common point.
    /// </summary>
    private readonly bool _touching;

    /// <summary>
    /// Distance betweee wire centers.
    /// </summary>
    private readonly double _distanceBetweenCenters;
    /// <summary>
    /// Distance between wire centers minus both radii.
    /// </summary>
    private readonly double _distanceBetweenWires;

    //-------------------------------------------------------------
    // Properties
    //-------------------------------------------------------------

    /// <summary>
    /// First wire of the pair.
    /// </summary>
    public WireOutputDesc Wire1 { get; }
    /// <summary>
    /// Second wire of the pair.
    /// </summary>
    public WireOutputDesc Wire2 { get; }

    //-------------------------------------------------------------
    // Commands
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Events
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Public methods
    //-------------------------------------------------------------

    /// <summary>
    /// In our case a new wire can be placed near the wire pair (symmetrically according to the line segment connecting centers of wires in the pair,
    /// so there will be 2 possible positions for the new wire).
    /// </summary>
    /// <param name="newWireRadius">Radius of the wire that will be placed near the wire pair.</param>
    /// <param name="possiblePosition1">Output parameter, first possible new wire position.</param>
    /// <param name="possiblePosition2">Output parameter, second possible new wire position.</param>
    /// <returns>True if possible positions were found, false otherwise.</returns>
    public bool CalcPossibleNeighborWirePositions(double newWireRadius, out Vector possiblePosition1, out Vector possiblePosition2)
    {
        if (!CanBothBeTouchedBy(newWireRadius))
            return false;

        // find possible positions from the triangle formed by wire centers
        // note that it's assumed that new wire is touching both wires in the pair
        var firstToNeighborDistance = Wire1.Radius + newWireRadius;
        var secondToNeighborDistance = Wire2.Radius + newWireRadius;

        //       New wire center
        //           /|\
        //          / |  \
        //         /  |    \
        //        /   |h     \
        //       /    |        \
        //      /    _|          \
        //     /____|_|____________\
        // Wire1  d              Wire 2
        // center                center

        // find the distances d and h 
        var d = (
                    firstToNeighborDistance * firstToNeighborDistance
                    - secondToNeighborDistance * secondToNeighborDistance
                    + _distanceBetweenCenters * _distanceBetweenCenters
                ) / (2.0 * _distanceBetweenCenters);
        var h = Math.Sqrt(firstToNeighborDistance * firstToNeighborDistance - d * d);

        // calculate unit vectors along the d and h segments
        var u = (Wire2.Center - Wire1.Center) / _distanceBetweenCenters;
        var v = new Vector(-u.Y, u.X); // perpendicular to u

        // both possible positions lie on the line that contain the h segment, but on the different sides
        possiblePosition1 = Wire1.Center + d * u + h * v;
        possiblePosition2 = Wire1.Center + d * u - h * v;

        return true;
    }

    //-------------------------------------------------------------
    // Protected methods
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------

    /// <summary>
    /// Checks if both wires in the pair can be touched by the 3rd wire with provided radius.
    /// </summary>
    /// <param name="wire3Radius">Radius of the 3rd wire.</param>
    /// <returns>True if they can be touched, false otherwise.</returns>
    private bool CanBothBeTouchedBy(double wire3Radius) => _touching || _distanceBetweenWires <= wire3Radius * 2.0;
}
