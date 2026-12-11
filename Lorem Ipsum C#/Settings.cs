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

    public class SentenceSettings
    {
        private int words = 8;

        /// <summary>Words in a sentence when no number is typed.</summary>
        public int Words { get => words; set => words = Settings.Clamp(value); }

        public bool Commas { get; set; } = true;

        public PunctuationStyle Punctuation { get; set; } = PunctuationStyle.Mixed;
    }

    public class ParagraphSettings
    {
        public const int MaxCount = 10;
        public const int MaxWordsPerSentence = 100;
        public const int MaxVariation = 50;

        private int sentences = 5;
        private int wordsPerSentence = 8;
        private int variation = 2;
        private int count = 1;

        /// <summary>Sentences in a paragraph when no number is typed.</summary>
        public int Sentences { get => sentences; set => sentences = Settings.Clamp(value); }

        /// <summary>Average words per sentence.</summary>
        public int WordsPerSentence { get => wordsPerSentence; set => wordsPerSentence = Settings.Clamp(value, max: MaxWordsPerSentence); }

        /// <summary>Sentences are up to this many words shorter or longer than <see cref="WordsPerSentence"/>.</summary>
        public int Variation { get => variation; set => variation = Settings.Clamp(value, min: 0, max: MaxVariation); }

        /// <summary>Number of paragraphs, separated by blank lines.</summary>
        public int Count { get => count; set => count = Settings.Clamp(value, max: MaxCount); }

        /// <summary>The first paragraph starts with "Lorem ipsum dolor sit amet, ...".</summary>
        public bool StartWithLoremIpsum { get; set; } = true;

        public bool Commas { get; set; } = true;

        public PunctuationStyle Punctuation { get; set; } = PunctuationStyle.Mixed;
    }

    public class WordSettings
    {
        private int count = 5;

        /// <summary>Words generated when no number is typed.</summary>
        public int Count { get => count; set => count = Settings.Clamp(value); }

        public WordSeparator Separator { get; set; } = WordSeparator.Space;

        public TextCase Case { get; set; } = TextCase.Lower;
    }

    public class TitleSettings
    {
        private int words = 4;

        /// <summary>Words in a title when no number is typed.</summary>
        public int Words { get => words; set => words = Settings.Clamp(value); }

        public TextCase Case { get; set; } = TextCase.Title;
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
