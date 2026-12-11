using System;
using System.Collections.Generic;
using Flow.Launcher.Plugin.LoremIpsumGenerator.Generators;

namespace Flow.Launcher.Plugin.LoremIpsumGenerator
{
    /// <summary>One kind of text the plugin can generate (sentence, paragraph, ...).</summary>
    /// <param name="Name">Query keyword; any prefix of it selects the type (e.g. "s", "sent").</param>
    /// <param name="Icon">Icon path relative to the plugin directory.</param>
    /// <param name="DefaultAmount">Amount (or range of amounts) used when the query contains no number.</param>
    /// <param name="Generate">
    /// Creates the text for an amount, using only the given <see cref="Random"/>. The last argument is a character limit:
    /// generation may stop once it is reached, returning an exact prefix of the full text for the same seed.
    /// </param>
    /// <param name="Blocks">
    /// How many blocks (e.g. paragraphs) one result contains. When it is more than 1, the result title uses
    /// the "_multi" translation key.
    /// </param>
    internal sealed record LoremType(
        string Name,
        string Icon,
        Func<Settings, AmountRange> DefaultAmount,
        Func<int, Settings, Random, int, string> Generate,
        Func<Settings, int>? Blocks = null)
    {
        private const string IconDir = @"Images\Icon8\Windows\";

        public const string ErrorIcon = IconDir + "icons8-error-512.png";

        public static readonly LoremType Sentence = new(
            "sentence", IconDir + "icons8-comma-512.png",
            s => s.Sentence.DefaultAmount(),
            (n, s, random, _) => LoremGenerator.Sentence(n, s.Sentence.Commas, s.Sentence.Punctuation, random));

        public static readonly LoremType Paragraph = new(
            "paragraph", IconDir + "icons8-paragraph-512.png",
            s => s.Paragraph.DefaultAmount(),
            (n, s, random, limit) =>
            {
                ParagraphSettings p = s.Paragraph;
                SentenceSettings? linked = p.UseSentenceSettings ? s.Sentence : null;
                return LoremGenerator.Paragraphs(p.Count, n, linked?.DefaultAmount() ?? p.SentenceLength(),
                    p.StartWithLoremIpsum, linked?.Commas ?? p.Commas, linked?.Punctuation ?? p.Punctuation, random, limit);
            },
            s => s.Paragraph.Count);

        public static readonly LoremType Words = new(
            "words", IconDir + "icons8-font-512.png",
            s => s.Words.DefaultAmount(),
            (n, s, random, limit) => LoremGenerator.Words(n, s.Words.Separator, s.Words.Case, random, limit));

        public static readonly LoremType Title = new(
            "title", IconDir + "icons8-type-512.png",
            s => s.Title.DefaultAmount(),
            (n, s, random, limit) => LoremGenerator.Title(n, s.Title.Case, random, limit));

        /// <summary>All types, in the order they are listed in Flow Launcher.</summary>
        public static readonly IReadOnlyList<LoremType> All = new[] { Sentence, Paragraph, Words, Title };
    }
}
