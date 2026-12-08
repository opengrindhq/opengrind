You are given a string `s` made only of `(` and `)`. The string is balanced, so every opening bracket has a matching closing bracket.

Score the string with these rules:

- A bare pair of brackets, `()`, is worth 1 point.
- Two balanced groups written one after the other are worth the sum of their points.
- A balanced group wrapped in an extra pair of brackets is worth twice its own points.

Return the score of `s`.

## Constraints

- `2 <= s.length <= 50`
- `s` holds only `(` and `)`
- `s` is balanced
