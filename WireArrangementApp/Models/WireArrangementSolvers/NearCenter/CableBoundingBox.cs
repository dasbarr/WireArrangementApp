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
/// Minimal bounding rectangle around all wires in the cable.
/// </summary>
public class CableBoundingBox
{
    /// <summary>
    /// Center of the bounding box.
    /// </summary>
    public Vector Center { get; private set; }
    /// <summary>
    /// Width or height of the bounding box, depends on which is larger.
    /// </summary>
    public double MaxSide { get; private set; }

    /// <summary>
    /// Position of the top left corner of the bounding box.
    /// </summary>
    public Vector TopLeftCorner { get; private set; }
    /// <summary>
    /// Position of the bottom right corner of the bounding box.
    /// </summary>
    public Vector BottomRightCorner { get; private set; }

    /// <summary>
    /// Extend the bounding box by adding a wire.
    /// </summary>
    /// <param name="wire">Wire to add.</param>
    public void AddWire(WireOutputDesc wire)
    {
        // update corners
        TopLeftCorner = new(
            Math.Min(TopLeftCorner.X, wire.Center.X - wire.Radius),
            Math.Max(TopLeftCorner.Y, wire.Center.Y + wire.Radius)
        );
        BottomRightCorner = new(
            Math.Max(BottomRightCorner.X, wire.Center.X + wire.Radius),
            Math.Min(BottomRightCorner.Y, wire.Center.Y - wire.Radius)
        );

        // calculate other bounding box parameters
        var width = BottomRightCorner.X - TopLeftCorner.X;
        var height = TopLeftCorner.Y - BottomRightCorner.Y;
        Center = new(
            TopLeftCorner.X + width * 0.5,
            BottomRightCorner.Y + height * 0.5
        );
        MaxSide = Math.Max(width, height);
    }

    /// <summary>
    /// Clear the bounding box.
    /// </summary>
    public void Clear()
    {
        Center = TopLeftCorner = BottomRightCorner = new();
    }
}
