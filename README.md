<p align="center">
    <img alt="Lorem Ipsum Generator" title="Lorem Ipsum Generator" src=".github/NewBannerV1.jpg" width="512">
</p>

<br>

<p align="center">
  <a href="https://github.com/ansi-sudo/Lorem-Ipsum-Generator/releases">
    <img alt="github" height="56" src="https://cdn.jsdelivr.net/npm/@intergrav/devins-badges@3/assets/cozy/available/github_vector.svg">
  </a>
  <a href="https://crowdin.com/project/lorem-ipsum-generator-flow-launcher">
    <img alt="crowdin" height="56" src="https://cdn.jsdelivr.net/npm/@intergrav/devins-badges@3/assets/cozy/translate/crowdin_vector.svg">
  </a>
</p>

A [Flow Launcher](https://www.flowlauncher.com/) plugin that generates Lorem Ipsum sentences, paragraphs, words and titles and copies them to your clipboard. No more opening a website every time you need placeholder text.

## Features
- Four types: sentences, paragraphs, words and Title Cased headlines
- Live preview of every type as you type
- Fixed amounts or random ranges, both in the query and as defaults
- Multiple paragraphs, optionally starting with "Lorem ipsum dolor sit amet, …"
- Commas, sentence endings, word separators and capitalization options
- Paragraphs can reuse the Sentence settings or have their own
- Handles huge amounts without slowing Flow Launcher down

## Screenshots

![Lorem Ipsum Generator in Flow Launcher](.github/screenshot.gif)

## How to install
Type this in Flow Launcher and press <kbd>Enter</kbd>.
```
pm install lorem
```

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

> - You can type the type's full name or any prefix of it (`sent`, `paragraph`).
> - The space before the number is optional (`lorem s12`).
> - Amounts go from 1 to 500. In a range the amount is picked at random every time, and the order doesn't matter (`12-5` works too).

## How to customize/configure

Every type has its own tab in the plugin settings.
```
Flow Launcher settings > Plugins > Lorem Ipsum Generator
```

<br>

Every type's default amount (used when you don't type a number) can be **Fixed** or a **Range**. A range picks a random amount every time. A number or range typed in the query overrides it. For paragraphs, the amount is the sentences per paragraph.

## Translations

The plugin is translated on [Crowdin](https://crowdin.com/project/lorem-ipsum-generator-flow-launcher). Missing your language or found a bad translation? Help out there.

## Feedback

Feel free to send feedback on the [issues page](https://github.com/ansi-sudo/Lorem-Ipsum-Generator/issues). Feature requests and bug reports are always welcome! Stars too :)

<details>
  <summary>Credits</summary>
  <ul>
    <li><a href="https://icons8.com/">Icons8</a> (Icons)</li>
    <li><a href="https://intergrav.github.io/devins-badges-docs/">Devin's badges</a> (Readme badges)</li>
    <li><a href="https://crowdin.com/">Crowdin</a> (Translations)</li>
  </ul>
</details>

<hr>

<a href="https://ko-fi.com/ansi">
  <img alt="ko-fi" height="56" src="https://cdn.jsdelivr.net/npm/@intergrav/devins-badges@3/assets/cozy/donate/kofi-singular_vector.svg">
</a>
