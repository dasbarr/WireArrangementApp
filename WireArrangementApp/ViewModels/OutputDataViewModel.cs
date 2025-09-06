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

using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using R3;
using WireArrangementApp.Misc;
using WireArrangementApp.Models.Logging;
using WireArrangementApp.Models.OutputData;
using WireArrangementApp.Models.Settings;
using WireArrangementApp.Resources.Localization;

namespace WireArrangementApp.ViewModels;

/// <summary>
/// View model for the OutputDataView.
/// </summary>
public partial class OutputDataViewModel(IOutputDataModel outputDataModel, IAppSettings appSettings, ILogger logger,
                                         CancellationTokenProvider cancellationTokenProvider) : BusyViewModelBase
{
    //-------------------------------------------------------------
    // Nested
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Class constants
    //-------------------------------------------------------------

    /// <summary>
    /// Filter for output file selection dialog.
    /// </summary>
    private const string cSaveFileDialogFilter = $"Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
    /// <summary>
    /// Default file name for the output file.
    /// </summary>
    private const string cDefaultOutputFileName = "output";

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

    public IAppSettings AppSettings => appSettings;

    public IReadOnlyBindableReactiveProperty<bool> HasOutput { get; } = outputDataModel.CableOutput
                                                                            .Select(x => x is not null)
                                                                            .ToReadOnlyBindableReactiveProperty();

    public IReadOnlyBindableReactiveProperty<CableOutputDesc> CableOutput { get; } = outputDataModel.CableOutput.ToReadOnlyBindableReactiveProperty();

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

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------

    [RelayCommand]
    private async Task SaveOutputToFile()
    {
        IsBusy = true;

        var saveFileDialog = new SaveFileDialog()
        {
            Filter = cSaveFileDialogFilter,
            FileName = cDefaultOutputFileName
        };
        var result = saveFileDialog.ShowDialog();
        if (result == true)
        {
            try
            {
                logger.Log(Localization.OutputStartSaving);

                var success = await outputDataModel.WriteToFileAsync(saveFileDialog.FileName, cancellationTokenProvider.Token);
                if (success)
                    logger.Log(Localization.OutputSavingFinished);
            }
            catch (OperationCanceledException)
            {
            }
            catch
            {
                logger.LogError(Localization.ErrorSavingOutputData);
            }
        }

        IsBusy = false;
    }
}
