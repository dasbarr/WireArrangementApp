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
using WireArrangementApp.Models.InputData;
using WireArrangementApp.Models.Logging;
using WireArrangementApp.Models.Settings;
using WireArrangementApp.Resources.Localization;
using WireArrangementApp.Utils.IO.Output;

namespace WireArrangementApp.Models.OutputData;

/// <summary>
/// Model for the cable output data. Allows to save the output data to the output file.
/// </summary>
public class OutputDataModel : ObservableObject, IOutputDataModel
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

    public OutputDataModel(ILogger logger, IAppSettings appSettings, IInputDataModel inputDataModel)
    {
        _logger = logger;
        _outputWriter = new TxtOutputWriter(appSettings);

        // remove output data from the previous calculation on input data change
        inputDataModel.WireInputData
            .Subscribe(_ => CableOutput.Value = null);
    }

    //-------------------------------------------------------------
    // Variables
    //-------------------------------------------------------------

    /// <summary>
    /// Writer for the output file.
    /// </summary>
    private readonly IOutputWriter _outputWriter;

    /// <summary>
    /// Application logger.
    /// </summary>
    private readonly ILogger _logger;

    //-------------------------------------------------------------
    // Properties
    //-------------------------------------------------------------

    /// <inheritdoc />
    public ReactiveProperty<CableOutputDesc> CableOutput { get; } = new();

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
    public async Task<bool> WriteToFileAsync(string outputFilePath, CancellationToken cancellationToken)
    {
        if (CableOutput.Value is null)
        {
            _logger.LogError(Localization.ErrorNoOutputData);
            return false;
        }

        using var fileStream = new FileStream(outputFilePath, FileMode.Create);
        using var streamWriter = new StreamWriter(fileStream);
        return await _outputWriter.WriteAsync(CableOutput.Value, streamWriter, cancellationToken);
    }

    //-------------------------------------------------------------
    // Protected methods
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------
}
