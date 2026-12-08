You get an array `nums` of `n` positive integers and `m` queries. Each query is `[index, k]`. At the start, no element is marked.

Apply the queries in order. For a query `[index, k]`:

1. Mark the element at position `index`, unless it is already marked.
2. Then mark `k` more unmarked elements, choosing the smallest values first. Among equal values, choose the smallest positions first. If fewer than `k` unmarked elements remain, mark all of them.

After each query, record the sum of the unmarked elements. Return the `m` recorded sums in order.

## Constraints

- `n == nums.length`
- `m == queries.length`
- `1 <= m <= n <= 10^5`
- `1 <= nums[i] <= 10^5`
- `queries[i].length == 2`
- `0 <= index, k <= n - 1` for each query
