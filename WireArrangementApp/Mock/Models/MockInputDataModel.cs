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
using R3;
using WireArrangementApp.Models.InputData;

namespace WireArrangementApp.Mock.Models;

/// <summary>
/// Mock version of the input data model. Returns the predefined wire data disregarding the input.
/// </summary>
public class MockInputDataModel : ObservableObject, IInputDataModel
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

    private readonly ReactiveProperty<IReadOnlyList<WireInputDesc>> _wireInputData = new();
    /// <inheritdoc />
    public ReadOnlyReactiveProperty<IReadOnlyList<WireInputDesc>> WireInputData => _wireInputData;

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
    public Task<bool> LoadDataAsync(string inputFilePath, CancellationToken cancellationToken)
    {
        _wireInputData.Value = new List<WireInputDesc>
            {
                new(0, 3),
                new(1, 2),
                new(2, 1)
            }
            .AsReadOnly();

        return Task.FromResult(true);
    }

    //-------------------------------------------------------------
    // Protected methods
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------
}
