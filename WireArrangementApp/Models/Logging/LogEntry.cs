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
/// Type of the log entry.
/// </summary>
public enum LogEntryType
{
    Info,
    Warning,
    Error
}

/// <summary>
/// Represents a single entry in the application log.
/// </summary>
public class LogEntry
{
    /// <summary>
    /// Entry creation timestamp.
    /// </summary>
    public DateTime Timestamp { get; } = DateTime.Now;

    /// <summary>
    /// Type of the log entry.
    /// </summary>
    public LogEntryType EntryType { get; init; }
    /// <summary>
    /// Log message.
    /// </summary>
    public string Message { get; init; }
}
