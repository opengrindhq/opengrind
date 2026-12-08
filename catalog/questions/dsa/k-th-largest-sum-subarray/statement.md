Given a list of integers `nums` and an integer `k`, look at every run of consecutive elements in `nums` that has at least one element. Each run has a sum.

Return the `k`-th largest of these sums, where 1 is the largest. Every run counts on its own, so two runs with the same sum take up two places.

## Constraints

- `1 <= nums.length <= 100`
- `-1000 <= nums[i] <= 1000`
- `1 <= k <= nums.length * (nums.length + 1) / 2`
