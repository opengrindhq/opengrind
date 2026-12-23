You are given a string `s` made of three characters: `(`, `)` and `*`. Each `*` is a wildcard. You may read it as `(`, as `)`, or as nothing at all, and different stars may be read differently.

A string is balanced when every `(` pairs with a `)` after it, every `)` pairs with a `(` before it, and no bracket is in two pairs. A string with no brackets left is balanced too.

Return `true` if at least one way of reading the stars makes `s` balanced, and `false` otherwise.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 100`
- `s` contains only `(`, `)` and `*`.
