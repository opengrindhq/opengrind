You are given an array of integers, `nums`, and an integer `k`. Find the longest subarray in which no value appears more than `k` times, and return its length.

A subarray is one or more values that sit next to each other in `nums`. Call it good when every value in it appears at most `k` times. The limit is on each value separately, not on the number of different values.

<figure data-figure="question"></figure>

A single value is always good, so the answer is at least 1.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= nums.length`
