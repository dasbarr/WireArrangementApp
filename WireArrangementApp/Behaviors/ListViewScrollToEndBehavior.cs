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
using System.Collections;
using System.Collections.Specialized;
using WireArrangementApp.Misc;

namespace WireArrangementApp.Behaviors;

/// <summary>
/// Behavior for scrolling to the CustomListView end on CustomListView source change.
/// </summary>
internal class CustomListViewScrollToEndBehavior : Behavior<CustomListView>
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
        HandleSubscription(AssociatedObject.ItemsSource as INotifyCollectionChanged, true);

        AssociatedObject.ItemsSourceChanged += OnItemsSourceChanged;
    }

    protected override void OnDetaching()
    {
        AssociatedObject.ItemsSourceChanged -= OnItemsSourceChanged;

        HandleSubscription(AssociatedObject.ItemsSource as INotifyCollectionChanged, false);
    }

    //-------------------------------------------------------------
    // Private methods
    //-------------------------------------------------------------

    private void OnItemsSourceChanged(IEnumerable oldSource, IEnumerable newSource)
    {
        // update subscription on items source change
        HandleSubscription(oldSource as INotifyCollectionChanged, false);
        HandleSubscription(newSource as INotifyCollectionChanged, true);
    }

    /// <summary>
    /// Handles subscription and unsubscription for the CollectionChanged event.
    /// </summary>
    /// <param name="changeableCollection">Target collection.</param>
    /// <param name="subscribe">If true, a subscription will be made (unsubscription otherwise).</param>
    private void HandleSubscription(INotifyCollectionChanged changeableCollection, bool subscribe)
    {
        if (changeableCollection is null)
            return;

        if (subscribe)
        {
            changeableCollection.CollectionChanged += OnItemsChanged;
        }
        else
        {
            changeableCollection.CollectionChanged -= OnItemsChanged;
        }
    }

    private void OnItemsChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        var lastItem = AssociatedObject.ItemsSource
            .Cast<object>()
            .LastOrDefault();

        AssociatedObject.ScrollIntoView(lastItem);
    }
}
