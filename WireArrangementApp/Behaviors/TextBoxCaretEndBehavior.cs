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

using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Controls;

namespace WireArrangementApp.Behaviors;

/// <summary>
/// Behaviour for moving the caret to the end of the text box on text change.
/// </summary>
internal class TextBoxCaretEndBehavior : Behavior<TextBox>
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

    protected override void OnAttached()
    {
        AssociatedObject.TextChanged += MoveCaretToEnd;
    }

    protected override void OnDetaching()
    {
        AssociatedObject.TextChanged -= MoveCaretToEnd;
    }

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------

    private void MoveCaretToEnd(object sender, RoutedEventArgs eventArgs)
    {
        AssociatedObject.ScrollToHorizontalOffset(double.MaxValue);
    }
}
