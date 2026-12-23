You are given a string `s` of letters and parentheses. Remove as few parentheses as possible so that the string left is valid.

A string is valid when every `(` is closed by its own `)` later in the string, and every `)` closes a `(` before it. Letters don't matter, so `a(b)` is valid. The empty string is valid too.

<figure data-figure="question"></figure>

Return every different valid string you can get with that fewest number of removals, each one once, in any order. Only parentheses can be removed, and the characters that stay keep their order. If `s` is already valid, it is the only answer.

## Constraints

- `1 <= s.length <= 25`
- `s` holds only lowercase English letters, `(` and `)`.
- `s` holds at most 20 parentheses.
