using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Flow.Launcher.Plugin.LoremIpsumGenerator.Generators
{
    /// <summary>
    /// Builds Lorem Ipsum text from the embedded word list. Stateless and thread-safe.
    /// </summary>
    /// <remarks>
    /// All randomness comes from the <see cref="Random"/> passed in, and text is built front to back. So the same seed
    /// always gives the same text, and generating with a <c>limit</c> gives an exact prefix of the full text. This lets
    /// the plugin build only a preview while typing and the full text on demand, without them ever disagreeing.
    /// </remarks>
    public static class LoremGenerator
    {
        private const string ResourceName = "LoremWords.txt";

        /// <summary>Extra builder capacity beyond <c>limit</c>: generation stops after the word/sentence that crosses it.</summary>
        private const int LimitSlack = 2048;

        /// <summary>The classic opening of every Lorem Ipsum text.</summary>
        private static readonly string[] Opening = { "lorem", "ipsum", "dolor", "sit", "amet" };

        private static readonly string[] Vocabulary = LoadWords();

        /// <summary>Separated words, e.g. "dolor magna tempor" or "dolor, magna, tempor".</summary>
        /// <param name="limit">Stop once the text has at least this many characters (the result is then a prefix).</param>
        public static string Words(int count, WordSeparator separator, TextCase textCase, Random random, int limit = int.MaxValue)
        {
            string sep = separator switch
            {
                WordSeparator.Comma => ", ",
                WordSeparator.NewLine => Environment.NewLine,
                _ => " "
            };

            var sb = new StringBuilder(Capacity((long)count * 9, limit));
            var picker = new WordPicker(random);

            for (int i = 0; i < count && sb.Length < limit; i++)
            {
                if (i > 0) sb.Append(sep);
                AppendWord(sb, picker.Next(), textCase, isFirst: i == 0);
            }

            return sb.ToString();
        }

        /// <summary>Words without punctuation in the given case, e.g. "Dolor Magna Tempor".</summary>
        public static string Title(int count, TextCase textCase, Random random, int limit = int.MaxValue) =>
            Words(count, WordSeparator.Space, textCase, random, limit);

        /// <summary>A single sentence with exactly <paramref name="wordCount"/> words.</summary>
        /// <remarks>At most 500 words (a few KB), so it is always generated whole.</remarks>
        public static string Sentence(int wordCount, bool commas, PunctuationStyle punctuation, Random random)
        {
            var sb = new StringBuilder(wordCount * 8);
            var picker = new WordPicker(random);
            AppendSentence(sb, wordCount, ref picker, startWithOpening: false, commas, punctuation);
            return sb.ToString();
        }

        /// <summary>
        /// <paramref name="paragraphCount"/> paragraphs of <paramref name="sentenceCount"/> sentences each,
        /// separated by blank lines. Sentence lengths are <paramref name="wordsPerSentence"/> ± <paramref name="variation"/>.
        /// </summary>
        /// <param name="limit">Stop once the text has at least this many characters (the result is then a prefix).</param>
        public static string Paragraphs(
            int paragraphCount, int sentenceCount, int wordsPerSentence, int variation,
            bool startWithOpening, bool commas, PunctuationStyle punctuation, Random random, int limit = int.MaxValue)
        {
            var sb = new StringBuilder(Capacity((long)paragraphCount * sentenceCount * wordsPerSentence * 8, limit));
            var picker = new WordPicker(random);

            for (int p = 0; p < paragraphCount && sb.Length < limit; p++)
            {
                if (p > 0) sb.Append(Environment.NewLine).Append(Environment.NewLine);

                for (int s = 0; s < sentenceCount && sb.Length < limit; s++)
                {
                    if (s > 0) sb.Append(' ');
                    int length = Vary(wordsPerSentence, variation, random);
                    AppendSentence(sb, length, ref picker, startWithOpening && p == 0 && s == 0, commas, punctuation);
                }
            }

            return sb.ToString();
        }

        /// <summary>Initial builder size: the size estimate, but never much more than <paramref name="limit"/>.</summary>
        private static int Capacity(long estimate, int limit) =>
            (int)Math.Min(estimate, Math.Min((long)limit + LimitSlack, int.MaxValue));

        private static void AppendSentence(
            StringBuilder sb, int wordCount, ref WordPicker picker,
            bool startWithOpening, bool commas, PunctuationStyle punctuation)
        {
            Random random = picker.Random;
            bool opening = startWithOpening && wordCount > Opening.Length;
            int lastComma = 0;

            for (int i = 0; i < wordCount; i++)
            {
                bool inOpening = opening && i < Opening.Length;
                string word = inOpening ? Opening[i] : picker.Next();

                if (i > 0) sb.Append(' ');
                AppendWord(sb, word, TextCase.Sentence, isFirst: i == 0);

                bool comma = opening && i == Opening.Length - 1
                    || commas && !inOpening && i >= 2 && i < wordCount - 2 && i - lastComma >= 3 && random.Next(100) < 15;

                if (comma)
                {
                    sb.Append(',');
                    lastComma = i;
                }
            }

            sb.Append(EndPunctuation(punctuation, random));
        }

        private static char EndPunctuation(PunctuationStyle style, Random random) =>
            style == PunctuationStyle.PeriodsOnly
                ? '.'
                : random.Next(100) switch
                {
                    < 80 => '.',
                    < 92 => '?',
                    _ => '!'
                };

        private static int Vary(int length, int variation, Random random) =>
            variation <= 0
                ? length
                : random.Next(Math.Max(1, length - variation), length + variation + 1);

        private static void AppendWord(StringBuilder sb, string word, TextCase textCase, bool isFirst)
        {
            switch (textCase)
            {
                case TextCase.Upper:
                    sb.Append(word.ToUpperInvariant());
                    break;
                case TextCase.Title:
                case TextCase.Sentence when isFirst:
                    sb.Append(char.ToUpperInvariant(word[0])).Append(word, 1, word.Length - 1);
                    break;
                default:
                    sb.Append(word);
                    break;
            }
        }

        private static string[] LoadWords()
        {
            using Stream stream = typeof(LoremGenerator).Assembly.GetManifestResourceStream(ResourceName)
                ?? throw new InvalidOperationException($"Embedded resource '{ResourceName}' not found.");
            using var reader = new StreamReader(stream);

            var words = new List<string>();
            while (reader.ReadLine() is { } line)
            {
                line = line.Trim().ToLowerInvariant();
                if (line.Length > 0) words.Add(line);
            }

            string[] result = words.Distinct().ToArray();
            if (result.Length < 2)
                throw new InvalidOperationException("The Lorem Ipsum word list needs at least two words.");

            return result;
        }

        /// <summary>Picks random words, never the same word twice in a row.</summary>
        private struct WordPicker
        {
            private int previous;
            private bool hasPrevious;

            public WordPicker(Random random)
            {
                Random = random;
                previous = 0;
                hasPrevious = false;
            }

            public Random Random { get; }

            public string Next()
            {
                int index;
                do index = Random.Next(Vocabulary.Length);
                while (hasPrevious && index == previous);

                previous = index;
                hasPrevious = true;
                return Vocabulary[index];
            }
        }
    }
}
