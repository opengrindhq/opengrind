You have a list of `n` numbers, at positions 1 to `n`, and a list of operations to run in order. Each operation is one of two kinds:

- A query `[1, i, j]` asks how many different values are at positions `i` through `j`, both included.
- An update `[2, i, x]` sets the number at position `i` to `x`. Every later query sees the change.

<figure data-figure="question"></figure>

Return the answers to the queries, in the order they appear. If there are no queries, return an empty list.

## Constraints

- `1 <= n <= 30000`
- `1 <= nums[k] <= 10^6`
- `1 <= ops.length <= 200000`
- In `[1, i, j]`, `1 <= i <= j <= n`.
- In `[2, i, x]`, `1 <= i <= n` and `1 <= x <= 10^6`.
