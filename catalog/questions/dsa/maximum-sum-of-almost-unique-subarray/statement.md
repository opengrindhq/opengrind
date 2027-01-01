You are given an array of integers `nums` and two integers `m` and `k`.

A window is a run of exactly `k` neighboring elements. A window is almost unique when it holds at least `m` different values.

Return the largest sum of an almost unique window. If no window is almost unique, return `0`.

The picture shows the fourth example.

<figure data-figure="question"></figure>

Values can repeat, and the sum counts every copy.

## Constraints

- `1 <= nums.length <= 2 * 10^4`
- `1 <= m <= k <= nums.length`
- `1 <= nums[i] <= 10^9`
