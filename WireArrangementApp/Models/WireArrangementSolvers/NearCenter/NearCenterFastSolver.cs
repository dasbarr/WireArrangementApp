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
using WireArrangementApp.Models.InputData;
using WireArrangementApp.Models.OutputData;
using Localization = WireArrangementApp.Resources.Localization.Localization;

namespace WireArrangementApp.Models.WireArrangementSolvers.NearCenter;

/// <summary>
/// Tries to put a new wires as close as possible to the center of the current cable bounding box. That bounding box will be updated
/// after each wire placement. A wire will be placed near the pair of already placed wires that are touching each other (in the single point).
/// New wire must touch each wire of the corresponding pair and will create 2 new wire pairs after the placement.
/// </summary>
public partial class NearCenterFastSolver : ObservableObject, IWireArrangementSolver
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

    /// <summary>
    /// Pairs of wires that are used for placing a new wire. 
    /// </summary>
    protected readonly List<WirePair> _wirePairs = [];
    /// <summary>
    /// Bounding box of the result cable. That bounding box is being updated duing the calculation.
    /// </summary>
    private readonly CableBoundingBox _cableBoundingBox = new();

    /// <summary>
    /// A result cable that contains calculated wire arrangement data.
    /// </summary>
    protected CableOutputDesc _resultCable;

    //-------------------------------------------------------------
    // Properties
    //-------------------------------------------------------------

    [ObservableProperty]
    private bool _selected;

    /// <inheritdoc />
    public virtual string ShortDesc => Localization.SolverNearCenterFastDesc;
    /// <inheritdoc />
    public virtual string Tooltip => Localization.SolverNearCenterFastTooltip;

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
        // make sure that everything is ready for the calculation
        Cleanup();

        _resultCable = new CableOutputDesc();
        var wiresForPlacement = wires
            .Select(x => new WireOutputDesc(x))
            .OrderByDescending(x => x.Radius)
            .ToList();

        // trivial case - we have only one wire
        if (wiresForPlacement.Count == 1)
        {
            var singleWire = wiresForPlacement[0];
            _resultCable.Radius = singleWire.Radius;
            _resultCable.Wires.Add(singleWire);
        }
        else
        {
            if (!ProcessWires(wiresForPlacement))
            {
                // something went wrong, wire arrangement is not possible
                Cleanup();
                return default;
            }

            // the wires have been placed, calculate the cable parameters
            CalcCableParams();
        }

        // cleanup and return result
        var resultCable = _resultCable;
        Cleanup();
        return resultCable;
    }

    //-------------------------------------------------------------
    // Protected methods
    //-------------------------------------------------------------

    /// <summary>
    /// Adds new wire pairs for the further calculations.
    /// </summary>
    /// <param name="sourcePair">A new wire was added near that wire pair.</param>
    /// <param name="wire">New pairs will contain that wire.</param>
    protected virtual void AddNewWirePairs(WirePair sourcePair, WireOutputDesc wire)
    {
        // add 2 pairs - one for each wire in the source pair
        // it's assumed that the wire touches each wire in the source pair
        _wirePairs.Add(new(sourcePair.Wire1, wire, true));
        _wirePairs.Add(new(sourcePair.Wire2, wire, true));
    }

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------

    /// <summary>
    /// Clears the auxiliary data used for calculations.
    /// </summary>
    private void Cleanup()
    {
        _resultCable = null;
        _wirePairs.Clear();
        _cableBoundingBox.Clear();
    }

    private bool ProcessWires(List<WireOutputDesc> wires)
    {
        // place the first 2 wires manually
        // 1st wire will be at (0, 0)
        var firstWire = wires[0];
        _resultCable.Wires.Add(firstWire);
        // 2nd wire will be above the 1st one
        var secondWire = wires[1];
        secondWire.Center = new Vector(0, firstWire.Radius + secondWire.Radius);
        _resultCable.Wires.Add(secondWire);

        // make the 1st wire pair manually
        _wirePairs.Add(new(firstWire, secondWire, true));

        // update the bounding box
        _cableBoundingBox.AddWire(firstWire);
        _cableBoundingBox.AddWire(secondWire);

        // process all other wires
        foreach (var wire in wires.Skip(2))
        {
            if (!TryPlaceWire(wire))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Tries to place a wire withing the result cable.
    /// </summary>
    /// <param name="wire">Wire to place.</param>
    /// <returns>True if wire was successfully placed, false otherwise.</returns>
    private bool TryPlaceWire(WireOutputDesc wire)
    {
        // place wire near the some wire pair (new wire should touch both wires in the pair)
        Vector? wirePosition = default;
        WirePair relatedWirePair = default;
        double distanceToCableCenterSquared = double.MaxValue;

        // choose new wire position to be the closest to the current cable center
        foreach (var wirePair in _wirePairs)
        {
            if (!TryGetWirePositionNearPair(wire.Radius, wirePair, out var possibleWirePosition))
                continue;

            var newDistanceToCenterSquared = (_cableBoundingBox.Center - possibleWirePosition).LengthSquared;
            if (newDistanceToCenterSquared < distanceToCableCenterSquared)
            {
                wirePosition = possibleWirePosition;
                relatedWirePair = wirePair;
                distanceToCableCenterSquared = newDistanceToCenterSquared;
            }
        }

        if (!wirePosition.HasValue)
            return false; // can't place the wire

        // add the wire to the cable
        wire.Center = wirePosition.Value;
        _resultCable.Wires.Add(wire);

        // update wire pairs
        AddNewWirePairs(relatedWirePair, wire);
        // update bounding box
        _cableBoundingBox.AddWire(wire);

        return true;
    }

    /// <summary>
    /// In this solver a wire can be placed near the pair of already placed wires. That method tries to find a feasible position for
    /// a particular wire and a particular wire pair.
    /// </summary>
    /// <param name="wireRadius">Radius of the wire that should be placed near the wire pair.</param>
    /// <param name="wirePair">The wire pair.</param>
    /// <param name="wirePosition">Output parameter, contains wire position if that position was found, otherwise contains Vector default value.</param>
    /// <returns>True if a feasible wire position was found, false otherwise.</returns>
    private bool TryGetWirePositionNearPair(double wireRadius, WirePair wirePair, out Vector wirePosition)
    {
        if (!wirePair.CalcPossibleNeighborWirePositions(wireRadius, out var possiblePosition1, out var possiblePosition2))
            return false; // can't place wire near that pair

        // a position closest to the current cable center needed to be checked first
        Vector[] possibleWirePositions = (possiblePosition1 - _cableBoundingBox.Center).LengthSquared < (possiblePosition2 - _cableBoundingBox.Center).LengthSquared
            ? [possiblePosition1, possiblePosition2]
            : [possiblePosition2, possiblePosition1];

        foreach (var possiblePosition in possibleWirePositions)
        {
            // check if a new wire does not overlap with already placed wires
            var overlapFound = false;
            foreach (var alreadyProcessedWire in _resultCable.Wires)
            {
                if (alreadyProcessedWire == wirePair.Wire1 || alreadyProcessedWire == wirePair.Wire2)
                    continue; // new wire will definitely not overlap with wires from the checked pair

                if ((possiblePosition - alreadyProcessedWire.Center).Length < (wireRadius + alreadyProcessedWire.Radius))
                {
                    overlapFound = true;
                    break;
                }
            }

            if (!overlapFound)
            {
                // we found a feasible position for the wire
                wirePosition = possiblePosition;
                return true;
            }
        }

        return false; // no feasible position for the wire near the wire pair
    }

    /// <summary>
    /// Calculates the cable center position and radius as a NLP problem solution using the ALGLIB library (minns package).
    /// See: https://www.alglib.net/nonlinear-programming/
    /// </summary>
    private void CalcCableParams()
    {
        // initial data (cable radius, cable center X, cable center Y)
        // use bounding box data as a starting point
        var x0 = new[] { _cableBoundingBox.MaxSide * 0.5, _cableBoundingBox.Center.X, _cableBoundingBox.Center.Y };
        // our variables are not scaled
        var variableScale = Enumerable
            .Repeat(1.0, 3)
            .ToArray();
        // epsilon value for algorithm termination
        double epsx = 0.000001;

        // some empirical values for the algorithm
        var algRadius = 0.1;
        var algPenalty = 50.0;

        // create an optimizer
        alglib.minnscreate(x0, out var state);
        alglib.minnssetalgoags(state, algRadius, algPenalty);
        alglib.minnssetcond(state, epsx, 0);
        alglib.minnssetscale(state, variableScale);

        // set box constraints
        var boxConstraintsLower = new[] { 0.0, _cableBoundingBox.TopLeftCorner.X, _cableBoundingBox.BottomRightCorner.Y };
        var boxConstraintsUpper = new[] {
            _cableBoundingBox.MaxSide, // actual cable radius can be a bit greater than the half of the bounding box max side, so use doubled value for sure
            _cableBoundingBox.BottomRightCorner.X,
            _cableBoundingBox.TopLeftCorner.Y
        };
        alglib.minnssetbc(state, boxConstraintsLower, boxConstraintsUpper);

        // set non-linear constraint count (the constraints itselves will be added explicitly to the Jacobian)
        // see https://www.alglib.net/translator/man/manual.csharp.html#example_minns_d_nlc
        // there will be 2 non-linear inequality constraints for each wire in the cable
        alglib.minnssetnlc(state, 0, _resultCable.Wires.Count * 2);

        // optimize
        alglib.minnsoptimize(state, MinnsParamSetter, null, null);
        alglib.minnsresults(state, out var optimizationResult, out var _);

        // set calculated params to the cable
        _resultCable.Radius = optimizationResult[0];
        _resultCable.Center = new(optimizationResult[1], optimizationResult[2]);
    }

    /// <summary>
    /// Sets parameters for the minns optimizer iteration.
    /// </summary>
    /// <param name="x">An input vector with current values for the algorithm (contains cable radius, cable center X and cable center Y).</param>
    /// <param name="fi">An output vector with function values for the algorithm.</param>
    /// <param name="jac">An output matrix - the problem's Jacobian.</param>
    /// <param name="obj">An input object with additional parameters for the algorithm (unused in our case).</param>
    private void MinnsParamSetter(double[] x, double[] fi, double[,] jac, object obj)
    {
        // a function vector is [cable_radius, value_for_first_constraint, value_for_second_constraint, ...]
        fi[0] = x[0];

        // First row of the Jacobian is dfi_i/dx_j => [1, 0, ..., 0] => the only non-zero value is the first one,
        // other values should not be set explicitly.
        jac[0, 0] = 1.0;

        // Other rows in the Jacobian are related to the non-linear constraints.
        // Each wire should be within the cable -> there will be 2 constraints for each wire:
        //     1) The distance (euclidean) between cable center and wire center should be greater than zero;
        //     2) The same distance should be less than (cable_radius - wire_radius).
        // Each constraint should be properly added to the output params (see https://www.alglib.net/translator/man/manual.csharp.html#example_minns_d_nlc )
        var constraintIndex = 0;
        foreach (var wire in _resultCable.Wires)
        {
            var euclDistance = Math.Sqrt(
                (wire.Center.X - x[1]) * (wire.Center.X - x[1]) + (wire.Center.Y - x[2]) * (wire.Center.Y - x[2])
            );
            if (euclDistance < double.Epsilon)
                euclDistance = double.Epsilon; // ensure that we will can calculate the inverted value later
            var invEuclDisance = 1.0 / euclDistance;
            if (double.IsInfinity(invEuclDisance))
                invEuclDisance = double.MaxValue;

            // first constraint
            constraintIndex++;
            // jac[constraintIndex, 0] is always zero, so it's not necessary to set it explicitly
            jac[constraintIndex, 1] = (wire.Center.X - x[1]) * invEuclDisance;
            jac[constraintIndex, 2] = (wire.Center.Y - x[2]) * invEuclDisance;
            fi[constraintIndex] = -euclDistance;

            // second constraint
            constraintIndex++;
            jac[constraintIndex, 0] = -1.0;
            jac[constraintIndex, 1] = -(wire.Center.X - x[1]) * invEuclDisance;
            jac[constraintIndex, 2] = -(wire.Center.Y - x[2]) * invEuclDisance;
            fi[constraintIndex] = euclDistance - x[0] + wire.Radius;
        }
    }
}
