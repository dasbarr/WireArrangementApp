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
using System.Reflection;

namespace WireArrangementApp.ViewModels.Windows;

/// <summary>
/// ViewModel for the About window.
/// </summary>
public partial class AboutWindowModel : ObservableObject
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

    /// <summary>
    /// Actuall app version.
    /// </summary>
    public string AppVersion => Assembly.GetExecutingAssembly().GetName().Version.ToString();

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

    /// <summary>
    /// Opens a browser with a specific uri.
    /// </summary>
    /// <param name="uri">Uri that was shown in the opened browser.</param>
    [RelayCommand]
    private void NavigateUri(string uri)
    {
        var processStartInfo = new System.Diagnostics.ProcessStartInfo(uri)
        {
            UseShellExecute = true
        };
        System.Diagnostics.Process.Start(processStartInfo);
    }
}
