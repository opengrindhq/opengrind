A hidden array holds `n` values, each 0 or 1. Return an index that holds the most common value, counting from 0. If zeros and ones are equally common, return -1.

You can't see the values. You're given `reader`, which offers two methods:

- `length()` returns `n`.
- `query(a, b, c, d)` takes four different indices in increasing order. It returns `4` if all four values are the same, `2` if three are the same and one differs, and `0` if they split two and two.

You may call `query` at most `2 * n` times. Any index that holds the most common value is accepted.

<figure data-figure="question"></figure>

## Constraints

- `5 <= n <= 10^5`
- Each value is 0 or 1.
