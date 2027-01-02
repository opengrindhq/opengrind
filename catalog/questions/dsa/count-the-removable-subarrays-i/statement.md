You are given a list of positive integers `nums`. Values may repeat. A subarray is a run of one or more neighbouring values.

Remove one subarray from `nums` and join what is left together, keeping the original order. The subarray is removable if what is left is strictly increasing: every value is bigger than the one before it. An empty list counts as strictly increasing.

Return how many removable subarrays `nums` has. Two subarrays count separately when they sit at different positions, even if their values match.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 50`
- `1 <= nums[i] <= 50`
