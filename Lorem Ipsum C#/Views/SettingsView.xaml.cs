using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using iNKORE.UI.WPF.Modern.Controls;

namespace Flow.Launcher.Plugin.LoremIpsumGenerator.Views
{
    /// <summary>
    /// Settings panel: a top NavigationView with one page of SettingsCards per type. Binds directly to the plugin's
    /// live <see cref="Settings"/>.
    /// </summary>
    public partial class SettingsView : UserControl
    {
        private readonly Action save;
        private bool loaded;
        private int selectedIndex = -1;

        public SettingsView(Settings settings, Action save)
        {
            this.save = save;
            DataContext = settings;
            InitializeComponent();

            foreach (DependencyObject element in LogicalDescendants(this))
            {
                switch (element)
                {
                    case ComboBox combo:
                        combo.GetBindingExpression(Selector.SelectedValueProperty)?.UpdateTarget();
                        combo.SelectionChanged += (_, _) => SaveIfLoaded();
                        break;

                    case NumberBox number:
                        number.ValueChanged += (_, e) =>
                        {
                            if (!double.IsNaN(e.OldValue)) SaveIfLoaded();
                        };
                        number.LostFocus += (_, _) => number.GetBindingExpression(NumberBox.ValueProperty)?.UpdateTarget();
                        break;

                    case ToggleSwitch toggle:
                        toggle.Toggled += (_, _) => SaveIfLoaded();
                        break;
                }
            }

            foreach (NavigationViewItem item in Navigation.MenuItems.OfType<NavigationViewItem>())
            {
                item.AddHandler(PreviewMouseLeftButtonUpEvent,
                    new MouseButtonEventHandler((_, _) => Navigation.SelectedItem = item), handledEventsToo: true);
                item.AddHandler(KeyUpEvent, new KeyEventHandler((_, e) =>
                {
                    if (e.Key is Key.Enter or Key.Space) Navigation.SelectedItem = item;
                }), handledEventsToo: true);
            }

            Navigation.SelectedItem = Navigation.MenuItems[0];

            Loaded += (_, _) => loaded = true;
            Unloaded += (_, _) => save();
        }

        private void SaveIfLoaded()
        {
            if (loaded) save();
        }

        /// <summary>
        /// Shows the page named by the selected item's Tag and hides the others. The new page slides in from the side
        /// of the selected tab while fading in, like WinUI's SlideNavigationTransitionInfo.
        /// </summary>
        private void NavigationSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            List<NavigationViewItem> items = sender.MenuItems.OfType<NavigationViewItem>().ToList();
            int index = args.SelectedItem is NavigationViewItem selected ? items.IndexOf(selected) : -1;
            int previousIndex = selectedIndex;
            selectedIndex = index;

            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].Tag is not string pageName || FindName(pageName) is not UIElement page) continue;

                if (i != index)
                {
                    page.Visibility = Visibility.Collapsed;
                    continue;
                }

                page.Visibility = Visibility.Visible;
                if (previousIndex >= 0 && previousIndex != index && SystemParameters.ClientAreaAnimation)
                    AnimateIn(page, fromRight: index > previousIndex);
            }
        }

        private static void AnimateIn(UIElement page, bool fromRight)
        {
            var ease = new ExponentialEase { EasingMode = EasingMode.EaseOut, Exponent = 7 };
            var translate = new TranslateTransform();
            page.RenderTransform = translate;

            translate.BeginAnimation(TranslateTransform.XProperty,
                new DoubleAnimation(fromRight ? 80 : -80, 0, TimeSpan.FromMilliseconds(400)) { EasingFunction = ease });
            page.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(250)) { EasingFunction = ease });
        }

        private static IEnumerable<DependencyObject> LogicalDescendants(DependencyObject parent)
        {
            IEnumerable<object> children = LogicalTreeHelper.GetChildren(parent).Cast<object>();

            if (parent is SettingsExpander expander)
                children = children.Append(expander.Content).Concat(expander.Items.Cast<object>()).Distinct();

            foreach (object child in children)
            {
                if (child is not DependencyObject element) continue;
                yield return element;
                foreach (DependencyObject descendant in LogicalDescendants(element)) yield return descendant;
            }
        }
    }
}
