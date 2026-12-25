You are given a string `s` made only of the brackets `(` and `)`.

The string is balanced when both of these hold:

- Every `(` has two `)` of its own. The two stand side by side, somewhere after that `(`.
- Every `)` belongs to one such pair, and every pair to one `(`.

So `())` and `(())))` are balanced, and `())(` is not.

You may insert `(` or `)` at any position, including the start and the end. You can't remove or move the brackets already there.

<figure data-figure="question"></figure>

Return the fewest insertions that make `s` balanced. If it is balanced already, return `0`.

## Constraints

- `1 <= s.length <= 10^5`
- `s[i]` is `(` or `)`
