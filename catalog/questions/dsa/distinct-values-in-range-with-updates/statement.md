You have a list of `n` numbers, at positions 1 to `n`. You are given a list of operations to run in order. Each operation is one of two kinds:

- A query `[1, i, j]` asks for the number of different values among the numbers at positions `i` through `j`, both included.
- An update `[2, i, x]` sets the number at position `i` to `x`.

Return the answers to the queries, in the order they appear. Updates give no output, but they change the numbers that later queries see.

## Constraints

- `1 <= n <= 30000`
- `1 <= nums[k] <= 10^6` for every position `k`
- `1 <= len(ops) <= 200000`
- Each operation is `[1, i, j]` with `1 <= i <= j <= n`, or `[2, i, x]` with `1 <= i <= n` and `1 <= x <= 10^6`.
- The list may contain no queries, in which case return an empty list.
