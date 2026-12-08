You get a list `nums` and a list of queries. Each query is a pair `[lo, hi]` of positions with `lo` no bigger than `hi`.

The score of a list is found by repeating one round until a single number is left. In one round, every neighbouring pair is replaced by the XOR of its two numbers, so a list of length `m` becomes a list of length `m - 1`. The last number left is the score. A list with one number scores that number.

For each query, look at every subarray of `nums` that lies entirely between positions `lo` and `hi`, both included. Return, for each query, the highest score among those subarrays.

## Constraints

- `1 <= nums.length <= 2000`
- `0 <= nums[i] <= 2^31 - 1`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `0 <= lo <= hi <= nums.length - 1`
