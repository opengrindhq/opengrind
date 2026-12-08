A hidden array holds only zeros and ones. You cannot read it directly. The `reader` object gives you two methods:

- `length()` returns the number of values, `n`.
- `query(a, b, c, d)` takes four different indices in increasing order. It returns 4 if all four values are the same, 2 if three are the same and one differs, and 0 if they split two and two.

Find an index that holds the most common value. If zeros and ones occur equally often, return -1.

Any index holding the most common value is accepted. You may call `query` at most `2 * n` times.

## Constraints

- `5 <= n <= 10^5`
- Each value is 0 or 1.
- `query` is called at most `2 * n` times.
