You get an array `nums` of `n` positive integers, where values may repeat, and a list of `m` queries. Each query is a pair `[index, k]`. At the start, no element is marked.

Apply the queries in order. For a query `[index, k]`:

1. Mark the element at position `index`. If it is already marked, nothing changes.
2. Then mark `k` more unmarked elements, smallest value first. Among equal values, the smaller position goes first. If fewer than `k` are left, mark all of them.

After each query, record the sum of the elements that are still unmarked, or 0 if none are.

<figure data-figure="question"></figure>

Return the `m` recorded sums in order. Marks stay from one query to the next.

## Constraints

- `n == nums.length`
- `m == queries.length`
- `1 <= m <= n <= 10^5`
- `1 <= nums[i] <= 10^5`
- `queries[i].length == 2`
- `0 <= index <= n - 1` for each query
- `0 <= k <= 10^5` for each query
