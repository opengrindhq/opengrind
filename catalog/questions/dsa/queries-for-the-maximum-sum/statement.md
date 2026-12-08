You get two arrays, `nums1` and `nums2`, each of length `n`. You also get a list of queries. Each query is a pair `[x, y]`.

For a query `[x, y]`, look at every index `j` where `nums1[j]` is at least `x` and `nums2[j]` is at least `y`. Among those indices, take the largest value of `nums1[j] + nums2[j]`. If no index qualifies, the answer for that query is -1.

Return one answer per query, in the same order as the queries.

## Constraints

- `1 <= n <= 10^5`
- `1 <= nums1[i], nums2[i] <= 10^9`
- `1 <= queries.length <= 10^5`
- Each query is `[x, y]` with `1 <= x, y <= 10^9`
