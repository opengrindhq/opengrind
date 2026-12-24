You are given a string `s` made only of `(` and `)`. It is balanced: every opening bracket has a matching closing bracket after it.

Score the string with these rules:

- A bare pair, `()`, is worth 1 point.
- Balanced groups written side by side are worth the sum of their points.
- A balanced group with a pair of brackets wrapped around it is worth twice its own points.

Return the score of `s`.

The picture below shows the first example. The bare pair is worth 1 and the wrapped one is worth 2, so the score is 3.

<figure data-figure="question"></figure>

## Constraints

- `2 <= s.length <= 50`
- `s` holds only `(` and `)`
- `s` is balanced
