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

namespace WireArrangementApp.Models.Logging;

/// <summary>
/// Common interface for all application loggers.
/// </summary>
public interface ILogger
{
    /// <summary>
    /// Adds a log entry.
    /// </summary>
    /// <param name="message">Log message.</param>
    /// <param name="logEntryType">Log entry type.</param>
    void Log(string message, LogEntryType logEntryType = LogEntryType.Info);
    /// <summary>
    /// Adds a warning log entry.
    /// </summary>
    /// <param name="warningMessage">Warning message.</param>
    void LogWarning(string warningMessage);
    /// <summary>
    /// Adds an error log entry.
    /// </summary>
    /// <param name="errorMessage">Error message.</param>
    void LogError(string errorMessage);
}
