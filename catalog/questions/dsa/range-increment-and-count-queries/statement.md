There are n boxes numbered from 0 to n - 1, and all of them are empty at the start.

You are given ranges, a list of operations to apply in order. Each operation is a pair [left, right] that adds one coin to every box from left to right, both included.

After all the operations, you are given queries. For each value x in queries, count the boxes that hold at least x coins. Return the counts in the same order as the queries.

## Constraints

- `1 <= n <= 10^5`
- `1 <= ranges.length <= 10^5`
- `0 <= left <= right <= n - 1` for every range
- `1 <= queries.length <= 10^5`
- `0 <= queries[i] <= 10^5`
