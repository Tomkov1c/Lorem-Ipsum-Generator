using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using iNKORE.UI.WPF.Modern.Controls;

namespace Flow.Launcher.Plugin.LoremIpsumGenerator.Views
{
    /// <summary>
    /// Settings panel: a top NavigationView with one page of SettingsCards per type. Binds directly to the plugin's
    /// live <see cref="Settings"/>.
    /// </summary>
    public partial class SettingsView : UserControl
    {
        private readonly Settings settings;
        private readonly Action save;
        private string lastSaved;
        private int selectedIndex = -1;

        public SettingsView(Settings settings, Action save)
        {
            this.settings = settings;
            this.save = save;
            DataContext = settings;
            InitializeComponent();

            foreach (DependencyObject element in LogicalDescendants(this))
            {
                switch (element)
                {
                    case ComboBox combo:
                        combo.GetBindingExpression(Selector.SelectedValueProperty)?.UpdateTarget();
                        combo.SelectionChanged += (_, _) => SaveIfChanged();
                        break;

                    case NumberBox number:
                        number.ValueChanged += (_, _) => SaveIfChanged();
                        number.LostFocus += (_, _) => number.GetBindingExpression(NumberBox.ValueProperty)?.UpdateTarget();
                        break;

                    case ToggleSwitch toggle:
                        toggle.Toggled += (_, _) => SaveIfChanged();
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

            foreach (string name in new[] { "Sentence", "Paragraph", "Words", "Title" })
                WireAmountMode(name);

            WireSentenceLink(settings.Paragraph.UseSentenceSettings);

            lastSaved = Snapshot();
            Unloaded += (_, _) => SaveIfChanged();
        }

        /// <summary>
        /// Shows the <c>{name}AmountFixed</c> card in Fixed mode or the <c>{name}AmountMin</c>/<c>Max</c> cards in Range
        /// mode, following the <c>{name}AmountMode</c> dropdown. If there is a <c>{name}Amount</c> expander, it is opened.
        /// </summary>
        /// <remarks>
        /// The expander is opened the first time it is actually visible, after layout. Expanding it any earlier leaves its
        /// items at zero height: IsExpanded="True" in XAML, on Loaded (which also fires on collapsed pages), or directly
        /// in IsVisibleChanged.
        /// </remarks>
        /// <param name="hidden">When this returns true, all three cards are hidden regardless of the mode.</param>
        /// <returns>Re-applies the visibility; call it when <paramref name="hidden"/> changes.</returns>
        private Action WireAmountMode(string name, Func<bool>? hidden = null)
        {
            if (FindName(name + "Amount") is SettingsExpander expander)
            {
                DependencyPropertyChangedEventHandler? expand = null;
                expand = (_, _) =>
                {
                    if (!expander.IsVisible) return;
                    expander.IsVisibleChanged -= expand;
                    Dispatcher.BeginInvoke(() => expander.IsExpanded = true, DispatcherPriority.Loaded);
                };
                expander.IsVisibleChanged += expand;
            }

            var mode = (ComboBox)FindName(name + "AmountMode");
            var cards = new[] { "Fixed", "Min", "Max" }.Select(part => (UIElement)FindName(name + "Amount" + part)).ToArray();

            void Update()
            {
                bool shown = hidden?.Invoke() != true;
                bool range = Equals(mode.SelectedValue, AmountMode.Range);
                cards[0].Visibility = shown && !range ? Visibility.Visible : Visibility.Collapsed;
                cards[1].Visibility = cards[2].Visibility = shown && range ? Visibility.Visible : Visibility.Collapsed;
            }

            mode.SelectionChanged += (_, _) => Update();
            Update();
            return Update;
        }

        /// <summary>
        /// "Use Sentence settings" in the paragraph's Sentences expander: while on, the paragraph's own sentence cards are
        /// hidden and a card with a button to the Sentence tab is shown instead.
        /// </summary>
        /// <param name="linked">The stored setting. The switch itself may not be bound yet (expander items get their
        /// DataContext late); it reports later changes through Toggled.</param>
        private void WireSentenceLink(bool linked)
        {
            Action updateWords = WireAmountMode("ParagraphWords", () => linked);

            void Update()
            {
                ParagraphLinkedCard.Visibility = linked ? Visibility.Visible : Visibility.Collapsed;
                foreach (UIElement card in new UIElement[] { ParagraphWordsCard, ParagraphCommasCard, ParagraphEndingsCard })
                    card.Visibility = linked ? Visibility.Collapsed : Visibility.Visible;
                updateWords();
            }

            ParagraphLinkSentence.Toggled += (_, _) =>
            {
                linked = ParagraphLinkSentence.IsOn;
                Update();
            };
            OpenSentenceTab.Click += (_, _) => Navigation.SelectedItem = Navigation.MenuItems[0];
            Update();
        }

        /// <summary>
        /// Saves only when a setting really changed. Editors also raise change events while their bindings initialise
        /// (for example when a page or expander is shown for the first time); comparing snapshots ignores those.
        /// </summary>
        private void SaveIfChanged()
        {
            string current = Snapshot();
            if (current == lastSaved) return;

            lastSaved = current;
            save();
        }

        private string Snapshot() => JsonSerializer.Serialize(settings);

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
