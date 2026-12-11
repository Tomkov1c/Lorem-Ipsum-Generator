<p align="center" style="width: 70%; margin: 0 auto;"><img src="./.github/NewBannerV1.jpg" alt="screenshot"></p>


# Lorem Ipsum Generator

Generate Lorem Ipsum paragraphs, sentences, words and titles from [Flow Launcher](https://www.flowlauncher.com/). The text is copied to your clipboard.

When I design I usually use Lorem Ipsum because I'm too lazy to write something myself. I usually go on a Lorem Ipsum generator I find on google, I wanted to remove the extra step, so I made this plugin that I could use from Flow Launcher.

## Usage

Type `lorem` to see every type with a preview. Press <kbd>Enter</kbd> (or <kbd>Ctrl</kbd>+<kbd>C</kbd>) to copy the previewed text.

| Query | Generates |
|---|---|
| `lorem s` / `lorem s 12` | A sentence (with 12 words) |
| `lorem p` / `lorem p 3` | A paragraph (with 3 sentences) |
| `lorem w` / `lorem w 5` | A string of words (5 words) |
| `lorem t` / `lorem t 4` | A Title Cased Headline (4 words) |
| `lorem s 5-12` | A sentence with a random length between 5 and 12 words (works for every type) |
| `lorem 10` | Every type, with 10 as the amount |

- You can type the type's full name or any prefix of it (`sent`, `paragraph`).
- The space before the number is optional (`lorem s12`).
- Amounts range from 1 to 500. In a range the amount is picked at random every time, and the order doesn't matter (`12-5` works too).

## Settings

Open Flow Launcher settings → Plugins → Lorem Ipsum Generator. Each type has its own section:

| Type | Settings |
|---|---|
| Sentence | Words per sentence, commas, sentence endings (mixed `. ? !` or periods only) |
| Paragraph | Sentences per paragraph, number of paragraphs, start with "Lorem ipsum", and for the sentences: words per sentence (fixed, or a random length per sentence within a range), commas, sentence endings — or "Use Sentence settings" to reuse the Sentence tab's |
| Words | Word count, separator (space, comma, new line), capitalization |
| Title | Words per title, capitalization (lowercase, Sentence case, Title Case, UPPERCASE) |

Every type's default amount (used when you don't type a number) can be **Fixed** or a **Range**; a range picks a random amount every time. The number or range you type in a query overrides it. For paragraphs, that amount is the sentences per paragraph.

## How to install
Type this in Flow Launcher and press enter.
```
pm install lorem
```

## Planned Features

- [x] Setting default range / amount
- [x] Type specific settings
- [ ] Length range and precision
- [ ] More types that can be generated

# Credits
* Icons by [Icon8](https://icons8.com/)

<a href="https://ko-fi.com/tomkliner">
  <img alt="ghsponsors-singular" height="56" src="https://cdn.jsdelivr.net/npm/@intergrav/devins-badges@3/assets/cozy/donate/kofi-singular_vector.svg">
</a>
