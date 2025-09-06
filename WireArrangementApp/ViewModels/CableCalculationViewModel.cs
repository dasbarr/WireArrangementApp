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
using R3;
using WireArrangementApp.Misc;
using WireArrangementApp.Models.InputData;
using WireArrangementApp.Models.Logging;
using WireArrangementApp.Models.OutputData;
using WireArrangementApp.Models.WireArrangementSolvers;
using WireArrangementApp.Models.WireArrangementSolvers.NearCenter;
using WireArrangementApp.Resources.Localization;

namespace WireArrangementApp.ViewModels;

/// <summary>
/// View model for the CableCalculationView.
/// </summary>
public partial class CableCalculationViewModel : BusyViewModelBase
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

    public CableCalculationViewModel(IInputDataModel inputDataModel, IOutputDataModel outputDataModel, ILogger logger,
                                     CancellationTokenProvider cancellationTokenProvider)
    {
        _inputDataModel = inputDataModel;
        _outputDataModel = outputDataModel;
        _logger = logger;
        _cancellationTokenProvider = cancellationTokenProvider;

        // calculation is possble when there is an input data
        HasDataToCalculate = inputDataModel.WireInputData
            .Select(x => x is not null)
            .ToReadOnlyBindableReactiveProperty();

        // init solvers
        Solvers = [new NearCenterFastSolver(), new NearCenterDenseSolver()];
        Solvers[0].Selected = true;
    }

    //-------------------------------------------------------------
    // Variables
    //-------------------------------------------------------------

    private readonly IInputDataModel _inputDataModel;
    private readonly IOutputDataModel _outputDataModel;
    private readonly ILogger _logger;
    private readonly CancellationTokenProvider _cancellationTokenProvider;

    //-------------------------------------------------------------
    // Properties
    //-------------------------------------------------------------

    /// <summary>
    /// If true, there is an input data that can be used for the wire arrangement calculation.
    /// </summary>
    public IReadOnlyBindableReactiveProperty<bool> HasDataToCalculate { get; }

    /// <summary>
    /// Different solvers that can be used for the wire arrangement calculation.
    /// </summary>
    public IReadOnlyList<IWireArrangementSolver> Solvers { get; }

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
    private async Task CalculateWireArrangement()
    {
        var inputData = _inputDataModel.WireInputData.CurrentValue;
        if (inputData is null || !inputData.Any())
        {
            _logger.LogError(Localization.ErrorCalculationNoInputData);
            return;
        }
        var selectedSolver = Solvers.FirstOrDefault(x => x.Selected);
        if (selectedSolver is null)
        {
            _logger.LogError(Localization.ErrorCalculationNoSolver);
            return;
        }

        IsBusy = true;

        // remove result cable data from the previous calculation
        _outputDataModel.CableOutput.Value = default;

        _logger.Log(Localization.CalculationStarted);
        try
        {
            var cable = await Task.Run(
                () => selectedSolver.FindCableWireArrangement(inputData),
                _cancellationTokenProvider.Token
            );

            if (cable is not null)
            {
                // everything is OK
                // make sure that cable origin is (0, 0)
                cable.MoveToOrigin();

                _outputDataModel.CableOutput.Value = cable;
                _logger.Log(Localization.CalculationFinished);
            }
            else
            {
                // something went wrong
                _logger.Log(Localization.ErrorCalculationWireArrangement);
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch
        {
            _logger.LogError(Localization.ErrorCalculationWireArrangement);
        }

        IsBusy = false;
    }
}
