You are given a string `s` made only of round brackets, `(` and `)`.

The string is valid when every bracket has a partner of its own: each `(` pairs with one `)` somewhere after it, and each `)` with one `(` somewhere before it.

In one move you insert one bracket, `(` or `)`, at any position, including the start and the end. You can't remove or move the brackets already there.

<figure data-figure="question"></figure>

Return the fewest moves that make `s` valid. If it is valid already, return `0`.

## Constraints

- `1 <= s.length <= 1000`
- `s[i]` is `(` or `)`
