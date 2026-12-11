using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using Flow.Launcher.Plugin.LoremIpsumGenerator.Views;

namespace Flow.Launcher.Plugin.LoremIpsumGenerator
{
    public class Main : IPlugin, IPluginI18n, ISettingProvider
    {
        /// <summary>Prefix of every translation key in Languages/*.xaml (keys are global in Flow Launcher).</summary>
        internal const string KeyPrefix = "flowlauncher_plugin_lorem_";

        private const int PreviewLength = 160;
        private const int ToolTipLength = 1000;

        /// <summary>
        /// While typing, text is only generated up to this many characters (~3,000 words). Anything shorter is
        /// complete; longer results keep just the preview and are generated in full when chosen.
        /// </summary>
        private const int EagerLimit = 20_000;

        /// <summary>
        /// "", "s", "sentence", "s 12", "s12", "12" – an optional type prefix followed by an optional number.
        /// </summary>
        private static readonly Regex QueryPattern = new(
            @"^(?<type>[a-z]*)\s*(?<amount>\d+)?$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private PluginInitContext context = null!;
        private Settings settings = null!;

        public void Init(PluginInitContext context)
        {
            this.context = context;
            settings = context.API.LoadSettingJsonStorage<Settings>();
        }

        public List<Result> Query(Query query)
        {
            Match match = QueryPattern.Match(query.Search.Trim());
            if (!match.Success)
                return new List<Result> { ErrorResult() };

            string typeToken = match.Groups["type"].Value;
            int? amount = ParseAmount(match.Groups["amount"]);

            var types = LoremType.All
                .Where(t => t.Name.StartsWith(typeToken, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (types.Count == 0)
                return new List<Result> { ErrorResult() };

            return types
                .Select((type, index) => CreateResult(type, amount, score: types.Count - index))
                .ToList();
        }

        /// <param name="typedAmount">The number from the query, or null to use the type's default from settings.</param>
        private Result CreateResult(LoremType type, int? typedAmount, int score)
        {
            int amount = typedAmount ?? type.DefaultAmount(settings);

            int seed = Random.Shared.Next();
            string text = type.Generate(amount, settings, new Random(seed), EagerLimit);
            bool complete = text.Length < EagerLimit;
            int blocks = type.Blocks?.Invoke(settings) ?? 1;

            Func<string> fullText = complete
                ? () => text
                : () => type.Generate(amount, settings, new Random(seed), int.MaxValue);

            return new Result
            {
                Title = ResultTitle(type, typedAmount, blocks),
                SubTitle = Preview(text),
                TitleToolTip = Translate($"{type.Name}_hint"),
                SubTitleToolTip = text.Length > PreviewLength ? Shorten(text, ToolTipLength) : null,
                IcoPath = type.Icon,
                CopyText = complete ? text : null,
                Score = score,
                Action = _ =>
                {
                    context.API.CopyToClipboard(fullText(), directCopy: true, showDefaultNotification: false);
                    return true;
                }
            };
        }

        /// <summary>
        /// Just the type ("Sentence", "3 paragraphs") by default; once a number is typed, the amount is added
        /// ("Sentence with 12 words"). See the key comment in Languages/en.xaml.
        /// </summary>
        private string ResultTitle(LoremType type, int? typedAmount, int blocks)
        {
            string key = type.Name + "_title";
            if (blocks > 1) key += "_multi";
            if (typedAmount is { } n) key += n == 1 ? "_amount_one" : "_amount";

            return string.Format(CultureInfo.CurrentCulture, Translate(key), typedAmount ?? 0, blocks);
        }

        private Result ErrorResult() => new()
        {
            Title = Translate("error_title"),
            SubTitle = Translate("error_subtitle"),
            IcoPath = LoremType.ErrorIcon
        };

        private static int? ParseAmount(Group group)
        {
            if (!group.Success) return null;
            return int.TryParse(group.Value, NumberStyles.None, CultureInfo.InvariantCulture, out int value)
                ? Settings.Clamp(value)
                : Settings.MaxAmount;
        }

        /// <summary>Single-line preview: paragraph breaks become " ¶ ", other line breaks become spaces.</summary>
        private static string Preview(string text)
        {
            string head = text.Length > PreviewLength * 4 ? text.Substring(0, PreviewLength * 4) : text;
            string line = head.Contains('\n')
                ? head.Replace(Environment.NewLine + Environment.NewLine, " ¶ ").Replace(Environment.NewLine, " ")
                : head;

            return Shorten(line, PreviewLength);
        }

        private static string Shorten(string text, int maxLength) =>
            text.Length <= maxLength ? text : string.Concat(text.AsSpan(0, maxLength).TrimEnd(), "…");

        private string Translate(string key) => context.API.GetTranslation(KeyPrefix + key);

        public string GetTranslatedPluginTitle() => Translate("plugin_name");

        public string GetTranslatedPluginDescription() => Translate("plugin_description");

        public void OnCultureInfoChanged(CultureInfo newCulture) { }

        public Control CreateSettingPanel() =>
            new SettingsView(settings, () => context.API.SaveSettingJsonStorage<Settings>());
    }
}
