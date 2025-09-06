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
using WireArrangementApp.Models.InputData;
using WireArrangementApp.Models.Logging;
using WireArrangementApp.Models.Settings;
using WireArrangementApp.Resources.Localization;

namespace WireArrangementApp.ViewModels;

/// <summary>
/// View model for the InputDataView.
/// </summary>
public partial class InputDataViewModel(IInputDataModel inputDataModel, IAppSettings appSettings, ILogger logger,
                                        CancellationTokenProvider cancellationTokenProvider) : BusyViewModelBase
{
    //-------------------------------------------------------------
    // Nested
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Class constants
    //-------------------------------------------------------------

    /// <summary>
    /// Filter for input file selection dialog.
    /// </summary>
    private const string cOpenFileDialogFilter = $"Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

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

    /// <summary>
    /// Application settings.
    /// </summary>
    public IAppSettings AppSettings => appSettings;

    private string _inputFilePath;
    /// <summary>
    /// Path to the input file selected by the user.
    /// </summary>
    public string InputFilePath
    {
        get => _inputFilePath;
        private set => SetProperty(ref _inputFilePath, value);
    }

    /// <summary>
    /// A list of wires user used as an input for the cable calculation.
    /// </summary>
    public IReadOnlyBindableReactiveProperty<IReadOnlyList<WireInputDesc>> WireInputData { get; } = inputDataModel.WireInputData.ToReadOnlyBindableReactiveProperty();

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
    private async Task SelectInputFile()
    {
        IsBusy = true;

        var openFileDialog = new OpenFileDialog()
        {
            Filter = cOpenFileDialogFilter
        };
        var result = openFileDialog.ShowDialog();
        if (result == true)
        {
            logger.Log(Localization.InputStartLoading);

            // clear old path
            InputFilePath = string.Empty;

            var dataLoadedSuccessfully = false;
            try
            {
                dataLoadedSuccessfully = await inputDataModel.LoadDataAsync(openFileDialog.FileName, cancellationTokenProvider.Token);
            }
            catch (OperationCanceledException)
            {
            }
            catch
            {
                logger.LogError(Localization.ErrorLoadingInputData);
            }

            if (dataLoadedSuccessfully)
            {
                // set a new path
                InputFilePath = openFileDialog.FileName;

                logger.Log(Localization.InputLoadingFinished);
            }
        }

        IsBusy = false;
    }
}
