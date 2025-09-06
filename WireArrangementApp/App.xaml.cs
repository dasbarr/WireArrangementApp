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

using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using WireArrangementApp.Misc;
using WireArrangementApp.Mock.Models;
using WireArrangementApp.Models.InputData;
using WireArrangementApp.Models.Logging;
using WireArrangementApp.Models.OutputData;
using WireArrangementApp.Models.Settings;
using WireArrangementApp.ViewModels;
using WireArrangementApp.ViewModels.Windows;
using WireArrangementApp.Views.Windows;

namespace WireArrangementApp;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App() : Application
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

#if MOCK_MODELS
    private static void RegisterModels(IServiceCollection serviceContainer)
    {
        serviceContainer.AddSingleton<IInputDataModel, MockInputDataModel>();
        serviceContainer.AddSingleton<IOutputDataModel, MockOutputDataModel>();
    }
#else
    private static void RegisterModels(IServiceCollection serviceContainer)
    {
        serviceContainer.AddSingleton<IInputDataModel, InputDataModel>();
        serviceContainer.AddSingleton<IOutputDataModel, OutputDataModel>();
    }
#endif

    private static void RegisterViewModels(IServiceCollection serviceContainer)
    {
        serviceContainer.AddTransient<InputDataViewModel>();
        serviceContainer.AddTransient<CableCalculationViewModel>();
        serviceContainer.AddTransient<CableVisualizationViewModel>();
        serviceContainer.AddTransient<OutputDataViewModel>();

        serviceContainer.AddTransient<MainWindowViewModel>();
    }

    private static void RegisterWindows(IServiceCollection serviceContainer)
    {
        serviceContainer.AddSingleton<MainWindow>();
        // settings window will be created without the DI container
    }

    //-------------------------------------------------------------
    // Constructor/finalizer
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Variables
    //-------------------------------------------------------------

    /// <summary>
    /// Dependency injection container.
    /// </summary>
    private ServiceProvider _serviceProvider;

    /// <summary>
    /// Global cancellation token source for the whole application.
    /// </summary>
    private readonly CancellationTokenSource _cancellationTokenSource = new();

    //-------------------------------------------------------------
    // Properties
    //-------------------------------------------------------------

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

    protected override void OnStartup(StartupEventArgs e)
    {
        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);

        _serviceProvider = serviceCollection.BuildServiceProvider();

        // show main window
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();

        base.OnStartup(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _cancellationTokenSource.Cancel();
        _serviceProvider.Dispose();

        base.OnExit(e);
    }

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------

    private void ConfigureServices(IServiceCollection serviceContainer)
    {
        serviceContainer.AddSingleton(new CancellationTokenProvider(_cancellationTokenSource.Token));

        var logger = new InMemoryLogger();
        serviceContainer.AddSingleton<ILogger>(logger);
        serviceContainer.AddSingleton(logger);

        var appSettings = new AppSettings();
        serviceContainer.AddSingleton<IAppSettings>(appSettings);
        serviceContainer.AddSingleton(appSettings);

        RegisterModels(serviceContainer);
        RegisterViewModels(serviceContainer);
        RegisterWindows(serviceContainer);
    }
}
