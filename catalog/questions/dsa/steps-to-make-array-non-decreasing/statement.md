You are given an array of positive integers `nums`.

<figure data-figure="question"></figure>

In one step, every element that is smaller than the element right before it is removed. All of these removals are decided on the array as it stands at the start of the step, and they happen together. The first element is never removed, because nothing comes before it.

Return the number of steps it takes until the array is non-decreasing. That means every element is at least as big as the one before it. If the array is already non-decreasing, return 0.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
