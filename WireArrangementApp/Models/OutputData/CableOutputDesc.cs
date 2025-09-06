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

namespace WireArrangementApp.Models.OutputData;

/// <summary>
/// Description of the output cable.
/// </summary>
public class CableOutputDesc
{
    /// <summary>
    /// Cable center coords.
    /// </summary>
    public Vector Center { get; set; }
    /// <summary>
    /// Cable radius.
    /// </summary>
    public double Radius { get; set; }
    /// <summary>
    /// Cable diameter.
    /// </summary>
    public double Diameter => Radius * 2.0;

    /// <summary>
    /// Wires within the cable.
    /// </summary>
    public List<WireOutputDesc> Wires { get; } = [];

    /// <summary>
    /// Moves the cable center and the wire centers in the way that the cable center will be at (0, 0).
    /// </summary>
    public void MoveToOrigin()
    {
        var offset = -Center;
        foreach (var wireDesc in Wires)
        {
            wireDesc.Center += offset;
        }
        Center = new Vector(0.0, 0.0);
    }
}
