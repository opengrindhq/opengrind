You are given a list of integers `nums` and two integers, `lower` and `upper`.

Take two different positions `i < j`. The pair is **fair** when `nums[i] + nums[j]` is at least `lower` and at most `upper`.

<figure data-figure="question"></figure>

Return the number of fair pairs. Numbers can repeat, and pairs are counted by position, so equal numbers at different positions form separate pairs. If no pair is fair, return 0.

The count can be too large for a 32-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- `-10^9 <= lower <= upper <= 10^9`
