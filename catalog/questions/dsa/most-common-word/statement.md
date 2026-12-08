You get a paragraph of text and a list of banned words. Find the word that appears most often in the paragraph and is not banned.

A word is a run of letters. Every other character separates words: spaces, and also the marks `!` `?` `'` `,` `;` and `.`. Capital letters do not matter, so `Ball`, `ball` and `BALL` are the same word. Banned words are given in lower case, and a word is banned whatever capitals it is written with.

It is guaranteed that at least one word is not banned, and that exactly one allowed word has the highest count.

Return that word in lower case.

## Constraints

- `1 <= paragraph.length <= 1000`
- The paragraph has only English letters, spaces and the marks `!` `?` `'` `,` `;` `.`
- `0 <= banned.length <= 100`
- `1 <= banned[i].length <= 10`
- Each banned word has only lower case English letters.
