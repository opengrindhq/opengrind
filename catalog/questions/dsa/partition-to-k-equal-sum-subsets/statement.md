You are given an array of positive integers `nums` and an integer `k`. Decide whether the numbers can be split into `k` groups so that:

- every number is in exactly one group,
- every group has at least one number, and
- all `k` groups have the same sum.

Return `true` if such a split exists, and `false` if it does not. Values may repeat, and a group can take its numbers from anywhere in the array.

<figure data-figure="question"></figure>

## Constraints

- `1 <= k <= nums.length <= 16`
- `1 <= nums[i] <= 10^4`
