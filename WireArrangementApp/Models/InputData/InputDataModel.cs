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
using System.IO;
using WireArrangementApp.Models.Logging;
using WireArrangementApp.Resources.Localization;
using WireArrangementApp.Utils.IO.Input;

namespace WireArrangementApp.Models.InputData;

/// <summary>
/// Model for the wires input data. Allows to load the input data from the input file.
/// </summary>
/// <param name="logger">Application logger.</param>
public class InputDataModel(ILogger logger) : ObservableObject, IInputDataModel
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
    /// Reader for the input file.
    /// </summary>
    private readonly IInputReader _inputReader = new TxtInputReader();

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
    public async Task<bool> LoadDataAsync(string inputFilePath, CancellationToken cancellationToken)
    {
        // remove old data
        _wireInputData.Value = null;

        if (!File.Exists(inputFilePath))
        {
            logger.LogError(Localization.ErrorNoInputFile);
            return false;
        }

        using var fileStream = new FileStream(inputFilePath, FileMode.Open);
        using var streamReader = new StreamReader(fileStream);
        var readingResult = await _inputReader.ReadAsync(streamReader, cancellationToken);

        if (!readingResult.Success)
        {
            // internal reading error
            logger.LogError(readingResult.Error);
            return false;
        }
        if (!readingResult.Wires.Any())
        {
            // no wires
            logger.LogError(Localization.ErrorInputNoWires);
            return false;
        }
        var nonPositiveRadiusWire = readingResult.Wires.FirstOrDefault(x => x.Radius <= double.Epsilon);
        if (nonPositiveRadiusWire is not null)
        {
            // wire has non-positive radius
            var error = string.Format(Localization.ErrorInputNonPositiveWireRadius, nonPositiveRadiusWire.Index);
            logger.LogError(error);
            return false;
        }

        // everything is ok, add loaded data
        _wireInputData.Value = readingResult.Wires;
        return true;
    }

    //-------------------------------------------------------------
    // Protected methods
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------
}
