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
using CommunityToolkit.Mvvm.Input;
using System.Windows;
using WireArrangementApp.Models.Logging;
using WireArrangementApp.Models.Settings;
using WireArrangementApp.Views.Windows;

namespace WireArrangementApp.ViewModels.Windows;

/// <summary>
/// View model for the MainWindow. 
/// </summary>
public partial class MainWindowViewModel : ObservableObject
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

    public MainWindowViewModel(InMemoryLogger logger, InputDataViewModel inputData, CableCalculationViewModel cableCalculation,
                               CableVisualizationViewModel cableVisualization, OutputDataViewModel outputData, AppSettings appSettings)
    {
        Logger = logger;
        InputData = inputData;
        CableCalculation = cableCalculation;
        CableVisualization = cableVisualization;
        OutputData = outputData;

        _appSettings = appSettings;
    }

    //-------------------------------------------------------------
    // Variables
    //-------------------------------------------------------------

    /// <summary>
    /// Application settings.
    /// </summary>
    private readonly AppSettings _appSettings;

    //-------------------------------------------------------------
    // Properties
    //-------------------------------------------------------------

    // view models for the child views
    public InMemoryLogger Logger { get; }
    public InputDataViewModel InputData { get; }
    public CableCalculationViewModel CableCalculation { get; }
    public CableVisualizationViewModel CableVisualization { get; }
    public OutputDataViewModel OutputData { get; }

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
    private void ShowSettingsWindow()
    {
        var settingsWindow = new AppSettingsWindow(_appSettings)
        {
            Owner = App.Current.MainWindow
        };
        settingsWindow.ShowDialog();
    }

    [RelayCommand]
    private void ShowAboutWindow()
    {
        var aboutWindow = new AboutWindow
        {
            Owner = App.Current.MainWindow
        };
        aboutWindow.ShowDialog();
    }

    [RelayCommand]
    private void ExitApp()
    {
        Application.Current.Shutdown();
    }
}
