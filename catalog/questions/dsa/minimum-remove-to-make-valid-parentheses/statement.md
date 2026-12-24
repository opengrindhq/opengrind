You are given a string `s` of lowercase letters, opening brackets `(` and closing brackets `)`. Remove as few brackets as you can so that the string left is valid, and return that string.

A string is valid when every `(` is closed by its own `)` later in the string, and every `)` closes its own `(` earlier in it. Letters don't matter, so `a(b)` is valid. The empty string is valid too.

<figure data-figure="question"></figure>

Only brackets can be removed, and the characters that stay keep their order. If `s` is already valid, return it as it is. When more than one string can be left after the fewest removals, return any one of them.

## Constraints

- `1 <= s.length <= 100000`
- `s` holds only lowercase English letters, `(` and `)`.
