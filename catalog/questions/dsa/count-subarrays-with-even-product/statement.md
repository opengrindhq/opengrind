Given an array `nums` of integers, count the subarrays whose product is even.

A subarray is a run of one or more neighbouring elements. Its product is all its values multiplied together, and a single value is its own product. Zero is even.

Two subarrays are different when they start or end at different positions, even if their values match.

<figure data-figure="question"></figure>

Return the count. If no subarray has an even product, return `0`.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- The answer can be larger than 32 bits, so return a 64-bit integer.
