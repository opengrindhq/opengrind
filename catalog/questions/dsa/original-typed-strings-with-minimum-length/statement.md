Riley types on a keyboard where a held key repeats its letter. The text on the screen is `word`.

Each letter Riley meant to type shows up on the screen one or more times in a row. So `word` comes from an intended text by writing each of its letters at least once, in order, with some letters written several times.

Count the different intended texts that could have produced `word` this way and that have at least `k` letters. The intended text may be `word` itself, when nothing was repeated.

Return the count modulo 1000000007.

## Constraints

- `1 <= word.length <= 5 * 10^5`
- `word` contains only lowercase English letters.
- `1 <= k <= 2000`
