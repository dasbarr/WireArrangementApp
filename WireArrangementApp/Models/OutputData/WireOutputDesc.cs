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
using WireArrangementApp.Models.InputData;

namespace WireArrangementApp.Models.OutputData;

/// <summary>
/// Description of the wire inside the output cable.
/// </summary>
/// <param name="wire">Wire input description.</param>
public class WireOutputDesc(WireInputDesc wire)
{
    /// <summary>
    /// Wire index in the input file.
    /// </summary>
    public uint Index => wire.Index;

    /// <summary>
    /// Wire radius.
    /// </summary>
    public double Radius => wire.Radius;
    /// <summary>
    /// Wire diameter.
    /// </summary>
    public double Diameter => Radius * 2.0;

    /// <summary>
    /// Wire center coords.
    /// </summary>
    public Vector Center { get; set; }
}
