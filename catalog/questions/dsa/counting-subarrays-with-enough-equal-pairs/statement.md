You are given an array `nums` of positive integers and an integer `k`.

An equal pair is two different positions that hold the same value. They don't have to be next to each other. Three copies of a value make three equal pairs, since any two of them form one.

A subarray is one or more neighboring values, taken in order. The whole array is a subarray too. A subarray is good when it contains at least `k` equal pairs. A pair counts only when both of its positions are inside the subarray.

<figure data-figure="question"></figure>

Return the number of good subarrays. Count by position: subarrays that start or end at different places count separately, even when their values match. The answer can be larger than a 32-bit integer. If no subarray is good, return 0.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i], k <= 10^9`
