An array of positive integers `nums`, a step count `k`, and a factor `multiplier` are provided.

Repeat the following process `k` times:
1. Find the smallest element in `nums`. If there is a tie, pick the earliest occurrence (the lowest index).
2. Replace that element in place with its value multiplied by `multiplier`.

Produce the updated array once all `k` steps are finished.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
- `1 <= k <= 10`
- `1 <= multiplier <= 5`
