You are given a list `nums` of positive integers and a positive integer `k`. Let `M` be the largest value in the whole of `nums`. Count the subarrays that hold `M` at least `k` times, and return that count.

A subarray is a run of numbers that sit next to each other in `nums`. A single number is one, and so is the whole list.

<figure data-figure="question"></figure>

Count by position: two subarrays that start or end at different places count as two, even when their numbers are the same. If no subarray holds `M` at least `k` times, return `0`. That is always so when `k` is larger than the list.

The count can be too large for a 32-bit integer, so return it as a 64-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
- `1 <= k <= 10^5`
