You are given an array `nums` of integers, none of them negative, and a list of queries. Each query is a pair `[x, m]`.

A query may use only the numbers in `nums` that are at most its limit `m`. Its answer is the largest value of `x XOR a`, where `a` is one of those numbers. If every number in `nums` is above `m`, the answer is `-1`.

XOR compares two numbers bit by bit. A bit of the result is 1 where the two bits differ, and 0 where they are the same.

<figure data-figure="question"></figure>

Return the answers in the order of the queries. `nums` may be in any order and may hold repeats.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `0 <= nums[j] <= 10^9`
- `0 <= x <= 10^9` and `0 <= m <= 10^9` for every query `[x, m]`
