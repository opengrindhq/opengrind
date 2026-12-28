You get two arrays, `nums1` and `nums2`, each of length `n`. Index `j` holds a pair of values, `nums1[j]` and `nums2[j]`. You also get a list of queries, each a pair `[x, y]`.

For a query `[x, y]`, a pair counts if `nums1[j]` is at least `x` and `nums2[j]` is at least `y`. The query's answer is the largest `nums1[j] + nums2[j]` among the pairs that count, or -1 if none does.

<figure data-figure="question"></figure>

Values may repeat. Return one answer per query, in the same order as the queries.

## Constraints

- `1 <= n <= 10^5`
- `1 <= nums1[i], nums2[i] <= 10^9`
- `1 <= queries.length <= 10^5`
- Each query is `[x, y]` with `1 <= x, y <= 10^9`
