## New
- **Live preview**: each result shows the generated text, and exactly that text is copied.
- Number-only queries (`lorem 12`) list every type with that amount.
- **Ranges**: `lorem s 5-12` picks a random amount between 5 and 12 every time. Each type's default amount can also be set to a range in the settings (Fixed / Range).
- Compact queries work again (`lorem s12`), as do full names (`lorem sentence 12`).
- Titles are now Title Cased.
- **Words** now generates a string of N words (it used to return a single word).
- Paragraphs can start with the classic "Lorem ipsum dolor sit amet, …" (on by default), and you can generate several paragraphs at once.
- Sentence lengths inside a paragraph vary naturally: each sentence picks a random length within a range you set (or use a fixed length). Paragraphs can also reuse the Sentence settings ("Use Sentence settings").
- Ctrl+C on a result copies the text too (for very large results over ~20,000 characters, Ctrl+C copies the preview; Enter copies everything).
- Redesigned settings: every type has its own section — default amounts, commas, sentence endings, paragraph count, sentence length (fixed or range), word separator (space, comma, new line) and capitalization (lowercase, Sentence case, Title Case, UPPERCASE).

## Fixed
- Settings are stored by Flow Launcher and are no longer lost when the plugin updates.
- Never repeats the same word twice in a row; no stray characters in the output.
- Amounts are limited to 1–500, so huge numbers can't freeze Flow Launcher. Very large results are only generated in full when you pick them, so typing stays fast and light.

## Note
Settings from v3 are not migrated. Set your defaults again in the plugin settings.
