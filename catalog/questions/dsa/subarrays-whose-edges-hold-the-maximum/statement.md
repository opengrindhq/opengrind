You get an array `nums` of positive integers. Count its subarrays whose first and last elements both equal the largest element of that subarray.

A subarray is one or more neighbouring elements, in order. A single element counts, because it is the first, the last and the largest.

<figure data-figure="question"></figure>

Values may repeat. Subarrays at different positions count separately, even when they hold the same numbers.

Return the count. It may not fit in a 32-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
