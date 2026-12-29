You are given a list of integers `nums` and an integer `k`. A run is one or more elements of `nums` that stand side by side. Each run has a sum.

Return the `k`-th largest of these sums, where the 1st is the largest. Every run counts on its own, so two runs with the same sum take up two places.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 100`
- `-1000 <= nums[i] <= 1000`
- `1 <= k <= nums.length * (nums.length + 1) / 2`, the number of runs
