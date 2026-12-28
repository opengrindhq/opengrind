You have a list of integers `nums` and a list of queries. Each query is `[l, r, k, v]`.

A query starts at index `l` and jumps `k` indices at a time, for as long as the index is at most `r`. At every index it lands on, including `l`, it replaces the value with `value * v` modulo 1000000007.

<figure data-figure="question"></figure>

Run all the queries in order. Then return the bitwise XOR of all the values in `nums`.

## Constraints

- `1 <= nums.length <= 10000`
- `0 <= nums[i] <= 10^9`
- `1 <= queries.length <= 10000`
- Each query is `[l, r, k, v]`, with `0 <= l <= r < nums.length`
- `1 <= k <= nums.length`
- `1 <= v <= 100000`
