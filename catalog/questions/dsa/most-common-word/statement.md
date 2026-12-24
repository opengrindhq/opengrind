You get a paragraph of text and a list of banned words. Return the word that appears most often in the paragraph and is not banned, in lower case.

A word is an unbroken run of letters. Every other character separates words: a space, or one of the marks `!` `?` `'` `,` `;` `.`. So `it's` is two words, `it` and `s`.

Capital letters don't matter: `Ball`, `ball` and `BALL` are the same word. A banned word is banned in any mix of capitals.

<figure data-figure="question"></figure>

At least one word in the paragraph is not banned, and exactly one of those words has the highest count.

## Constraints

- `1 <= paragraph.length <= 1000`
- The paragraph has only English letters, spaces and the marks `!` `?` `'` `,` `;` `.`
- `0 <= banned.length <= 100`
- `1 <= banned[i].length <= 10`
- Each banned word has only lower case English letters.
