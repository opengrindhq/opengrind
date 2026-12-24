You are given a list of integers `nums` and an integer `k`. Decide whether two different positions hold the same value and are at most `k` apart.

Positions `i` and `j` are `|i - j|` apart, so neighbours are 1 apart. A pair exactly `k` apart counts.

Return `true` if such a pair exists, and `false` otherwise. The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- `0 <= k <= 10^5`
