You are given an array `nums` of non-negative integers and a list of queries. Query `i` is a pair `[x, m]`.

For each query, consider only the numbers in `nums` that are at most `m`. The query's answer is the largest value you get by XOR-ing `x` with one of those numbers. If no number in `nums` is at most `m`, the answer is -1.

Return the answers for all queries, in order. XOR is the bitwise exclusive-or of two non-negative integers.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `0 <= nums[j] <= 10^9`
- `0 <= x <= 10^9` and `0 <= m <= 10^9` for every query `[x, m]`
