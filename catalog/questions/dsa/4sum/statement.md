You are given a list of integers `nums` and an integer `target`. Values may repeat, and any of them can be negative.

Find every group of four values that adds up to `target`. The four values must come from four different positions, so a group may hold equal values.

<figure data-figure="question"></figure>

Return each group as a list of its four values. List a group once, even if other positions give the same four values. The groups, and the values inside each one, may be in any order. If there are none, return an empty list.

## Constraints

- `1 <= nums.length <= 200`
- `-10^9 <= nums[i] <= 10^9`
- `-10^9 <= target <= 10^9`
