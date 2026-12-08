You get two lists of whole numbers: `a` with `n` entries and `b` with `n + 1` entries. Reshape `a` until it matches `b`.

One step changes a single entry of `a` by exactly 1, up or down. Another step takes any entry that is in `a` at that moment, copies its value, and appends the copy to the end of `a`.

Two lists match when they hold the same values with the same repetition counts, in any order.

Return the fewest steps that turn `a` into a list matching `b`.

## Constraints

- `1 <= n <= 10^5`
- `0 <= a[i] <= 10^9`
- `0 <= b[i] <= 10^9`
- `b` has length `n + 1`
