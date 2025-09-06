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
using System.Collections.ObjectModel;

namespace WireArrangementApp.Models.Logging;

/// <summary>
/// Application logger that stores log entries in memory during the application. Log entries will not be stored on the disk.
/// </summary>
public partial class InMemoryLogger : ILogger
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
    /// Accumulates log entries during the app run.
    /// </summary>
    public ObservableCollection<LogEntry> LogEntries { get; } = [];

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
    public void Log(string message, LogEntryType logEntryType = LogEntryType.Info)
    {
        LogEntries.Add(new LogEntry
        {
            EntryType = logEntryType,
            Message = message
        });
    }
    /// <inheritdoc />
    public void LogWarning(string warningMessage) => Log(warningMessage, LogEntryType.Warning);
    /// <inheritdoc />
    public void LogError(string errorMessage) => Log(errorMessage, LogEntryType.Error);

    //-------------------------------------------------------------
    // Protected methods
    //-------------------------------------------------------------

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------

    [RelayCommand]
    private void ClearLog() => LogEntries.Clear();
}
