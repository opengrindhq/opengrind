You get a string `s` of English letters. Two letters side by side are a bad pair when they are the same letter in different cases, in either order: `aA` and `Zz` are bad pairs, `aa` is not.

Remove a bad pair, and the letters on its two sides become neighbours. Keep removing until no bad pair is left.

Return the string that is left. It may be empty. Any order of removals leaves the same string.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 100`
- `s` contains only lowercase and uppercase English letters.
