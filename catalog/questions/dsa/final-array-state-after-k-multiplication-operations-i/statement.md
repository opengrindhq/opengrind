You are given a list of positive integers `nums`, and two integers `k` and `multiplier`.

Do this operation `k` times:

1. Find the smallest number in `nums`. If several numbers tie, take the one that comes first (the lowest index).
2. Replace it, in the same place, with its value times `multiplier`.

Return the list after all `k` operations.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
- `1 <= k <= 10`
- `1 <= multiplier <= 5`
