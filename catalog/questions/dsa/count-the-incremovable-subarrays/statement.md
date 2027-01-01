You are given an array `nums` of positive integers. Values may repeat.

Remove one contiguous, non-empty part of `nums` and keep the rest in its original order. The part is **incremovable** if what is left is strictly increasing: each kept value is larger than the kept value before it. One value alone counts as strictly increasing, and so does an empty array.

<figure data-figure="question"></figure>

Return how many incremovable parts `nums` has. Two parts at different positions are different, even when they hold the same values. Removing the whole array counts as one of them.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
