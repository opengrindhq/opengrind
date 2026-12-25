The letters of a standard keyboard sit on three rows:

- top: `qwertyuiop`
- middle: `asdfghjkl`
- bottom: `zxcvbnm`

You get a list of words, `words`. Return the words whose letters all sit on the same row. Different words may use different rows.

A capital letter is on the same row as its small letter: `Q` and `q` share a key. Return each word exactly as it was given, in the original order. If a word appears more than once, keep every copy. If no word qualifies, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 20`
- `1 <= words[i].length <= 100`
- Each word contains only English letters, in upper or lower case.
