An array is special when every two neighbouring elements have different parity: one is even and the other is odd. A single element is always special.

You are given an array `nums` and a list of `queries`. Each query is a pair `[from, to]`, and asks about the part of `nums` from index `from` to index `to`, with both ends included. For each query, say whether that part is special.

Return a list of booleans, one per query, in the same order as the queries.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `0 <= queries[i][0] <= queries[i][1] <= nums.length - 1`
