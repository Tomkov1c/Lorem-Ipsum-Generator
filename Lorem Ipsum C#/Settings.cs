using System;

namespace Flow.Launcher.Plugin.LoremIpsumGenerator
{
    /// <summary>
    /// User settings, one section per type. Persisted by Flow Launcher (LoadSettingJsonStorage /
    /// SaveSettingJsonStorage) in its user data folder, so they survive plugin updates.
    /// Numeric setters clamp, so hand-edited JSON or UI input can never produce invalid values.
    /// </summary>
    public class Settings
    {
        /// <summary>Largest amount accepted from settings or a query.</summary>
        public const int MaxAmount = 500;

        private SentenceSettings sentence = new();
        private ParagraphSettings paragraph = new();
        private WordSettings words = new();
        private TitleSettings title = new();

        public SentenceSettings Sentence { get => sentence; set => sentence = value ?? new(); }
        public ParagraphSettings Paragraph { get => paragraph; set => paragraph = value ?? new(); }
        public WordSettings Words { get => words; set => words = value ?? new(); }
        public TitleSettings Title { get => title; set => title = value ?? new(); }

        public static int Clamp(int value, int min = 1, int max = MaxAmount) => Math.Clamp(value, min, max);
    }

    /// <summary>
    /// The default amount of a type, used when no number is typed: either a fixed number, or a range from which a
    /// random amount is picked every time.
    /// </summary>
    public abstract class AmountSettings
    {
        private int rangeMin;
        private int rangeMax;

        protected AmountSettings(int rangeMin, int rangeMax)
        {
            this.rangeMin = rangeMin;
            this.rangeMax = rangeMax;
        }

        public AmountMode AmountMode { get; set; } = AmountMode.Fixed;

        /// <summary>Smallest amount in <see cref="AmountMode.Range"/> mode.</summary>
        public int RangeMin { get => rangeMin; set => rangeMin = Settings.Clamp(value); }

        /// <summary>Largest amount in <see cref="AmountMode.Range"/> mode.</summary>
        public int RangeMax { get => rangeMax; set => rangeMax = Settings.Clamp(value); }

        /// <summary>The amount in <see cref="AmountMode.Fixed"/> mode.</summary>
        protected abstract int FixedAmount { get; }

        public AmountRange DefaultAmount() =>
            AmountMode == AmountMode.Range ? new AmountRange(RangeMin, RangeMax) : new AmountRange(FixedAmount, FixedAmount);
    }

    /// <summary>An inclusive range of amounts; Min == Max for a fixed amount. The bounds may be given in either order.</summary>
    public readonly record struct AmountRange
    {
        public AmountRange(int a, int b)
        {
            Min = Math.Min(a, b);
            Max = Math.Max(a, b);
        }

        public int Min { get; }

        public int Max { get; }

        /// <summary>A random amount within the range, bounds included.</summary>
        public int Pick(Random random) => Min == Max ? Min : random.Next(Min, Max + 1);
    }

    public class SentenceSettings : AmountSettings
    {
        private int words = 8;

        public SentenceSettings() : base(5, 12) { }

        /// <summary>Words in a sentence when no number is typed (fixed mode).</summary>
        public int Words { get => words; set => words = Settings.Clamp(value); }

        public bool Commas { get; set; } = true;

        public PunctuationStyle Punctuation { get; set; } = PunctuationStyle.Mixed;

        protected override int FixedAmount => Words;
    }

    public class ParagraphSettings : AmountSettings
    {
        public const int MaxCount = 10;
        public const int MaxWordsPerSentence = 100;

        private int sentences = 5;
        private int wordsPerSentence = 8;
        private int wordsMin = 6;
        private int wordsMax = 10;
        private int count = 1;

        public ParagraphSettings() : base(3, 7) { }

        /// <summary>Sentences in a paragraph when no number is typed (fixed mode).</summary>
        public int Sentences { get => sentences; set => sentences = Settings.Clamp(value); }

        /// <summary>Length of the sentences: every sentence the same, or a random length per sentence.</summary>
        public AmountMode WordsMode { get; set; } = AmountMode.Range;

        /// <summary>Words in every sentence (fixed mode).</summary>
        public int WordsPerSentence { get => wordsPerSentence; set => wordsPerSentence = Settings.Clamp(value, max: MaxWordsPerSentence); }

        /// <summary>Fewest words in a sentence (range mode).</summary>
        public int WordsMin { get => wordsMin; set => wordsMin = Settings.Clamp(value, max: MaxWordsPerSentence); }

        /// <summary>Most words in a sentence (range mode).</summary>
        public int WordsMax { get => wordsMax; set => wordsMax = Settings.Clamp(value, max: MaxWordsPerSentence); }

        /// <summary>The length each sentence picks its word count from.</summary>
        public AmountRange SentenceLength() =>
            WordsMode == AmountMode.Range ? new AmountRange(WordsMin, WordsMax) : new AmountRange(WordsPerSentence, WordsPerSentence);

        /// <summary>Number of paragraphs, separated by blank lines.</summary>
        public int Count { get => count; set => count = Settings.Clamp(value, max: MaxCount); }

        /// <summary>
        /// Sentences in paragraphs use the Sentence tab's length, commas and endings instead of
        /// <see cref="WordsMode"/>/<see cref="WordsPerSentence"/>/<see cref="WordsMin"/>/<see cref="WordsMax"/>, <see cref="Commas"/> and <see cref="Punctuation"/>.
        /// </summary>
        public bool UseSentenceSettings { get; set; }

        /// <summary>The first paragraph starts with "Lorem ipsum dolor sit amet, ...".</summary>
        public bool StartWithLoremIpsum { get; set; } = true;

        public bool Commas { get; set; } = true;

        public PunctuationStyle Punctuation { get; set; } = PunctuationStyle.Mixed;

        protected override int FixedAmount => Sentences;
    }

    public class WordSettings : AmountSettings
    {
        private int count = 5;

        public WordSettings() : base(3, 8) { }

        /// <summary>Words generated when no number is typed (fixed mode).</summary>
        public int Count { get => count; set => count = Settings.Clamp(value); }

        public WordSeparator Separator { get; set; } = WordSeparator.Space;

        public TextCase Case { get; set; } = TextCase.Lower;

        protected override int FixedAmount => Count;
    }

    public class TitleSettings : AmountSettings
    {
        private int words = 4;

        public TitleSettings() : base(2, 6) { }

        /// <summary>Words in a title when no number is typed (fixed mode).</summary>
        public int Words { get => words; set => words = Settings.Clamp(value); }

        public TextCase Case { get; set; } = TextCase.Title;

        protected override int FixedAmount => Words;
    }

    public enum AmountMode
    {
        Fixed,
        /// <summary>A random amount between <see cref="AmountSettings.RangeMin"/> and <see cref="AmountSettings.RangeMax"/>.</summary>
        Range
    }

    public enum PunctuationStyle
    {
        /// <summary>Mostly periods, sometimes "?" or "!".</summary>
        Mixed,
        PeriodsOnly
    }

    public enum WordSeparator
    {
        Space,
        Comma,
        NewLine
    }

    public enum TextCase
    {
        /// <summary>all words lowercase</summary>
        Lower,
        /// <summary>First word capitalized</summary>
        Sentence,
        /// <summary>Every Word Capitalized</summary>
        Title,
        /// <summary>ALL UPPERCASE</summary>
        Upper
    }
}
