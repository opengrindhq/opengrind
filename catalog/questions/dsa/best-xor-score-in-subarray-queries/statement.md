You get a list of integers, `nums`, and a list of queries. Each query is a pair `[lo, hi]` of positions in `nums`, counted from 0.

Every list of numbers has a **score**. To find it, repeat one round until a single number is left. A round replaces each pair of neighbours with their XOR, so the list gets one shorter. The number left is the score. A list with one number scores that number.

For example, `[6, 3, 5, 9]` becomes `[5, 6, 12]`, then `[3, 10]`, then `[9]`. Its score is 9.

A subarray is a run of neighbouring numbers, at least one long. For each query, look at every subarray that lies entirely inside positions `lo` to `hi`, both included. Find the highest score among them.

Return one answer per query, in the order of the queries.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 2000`
- `0 <= nums[i] <= 2^31 - 1`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `0 <= lo <= hi <= nums.length - 1`
