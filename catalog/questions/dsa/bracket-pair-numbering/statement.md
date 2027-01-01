You are given a balanced string `s` of round brackets. Every `(` has exactly one matching `)` after it. Pairs can be side by side or one inside another.

Give every bracket a number:

- The two brackets of a matching pair get the same number.
- Pairs are numbered in the order of their opening brackets. The pair that opens first gets 1, the next pair to open gets 2, and so on.

Return a list with one number for each character of `s`, in string order.

<figure data-figure="question"></figure>

## Constraints

- `2 <= len(s) <= 10^5`
- `s` holds only `(` and `)`
- `s` is balanced: it has as many `(` as `)`, and no prefix has more `)` than `(`
