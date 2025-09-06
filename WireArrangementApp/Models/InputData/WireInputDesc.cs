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

namespace WireArrangementApp.Models.InputData;

/// <summary>
/// Description of the wire input.
/// </summary>
/// <param name="index">Wire index in the input file.</param>
/// <param name="radius">Wire radius.</param>
public class WireInputDesc(uint index, double radius)
{
    /// <summary>
    /// Wire index in the input file.
    /// </summary>
    public uint Index => index;
    /// <summary>
    /// Wire radius.
    /// </summary>
    public double Radius => radius;
}
