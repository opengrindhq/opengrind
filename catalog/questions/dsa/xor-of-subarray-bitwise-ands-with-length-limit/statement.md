You get a list `nums` of integers, none of them negative, and an integer `k`.

A subarray is one or more neighbouring elements of the list. Take every subarray with at most `k` elements and work out the bitwise AND of its elements. A subarray of one element has that element as its AND.

Return the bitwise XOR of all those AND results. Each subarray counts by its position, so two subarrays holding the same values both count.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= k <= nums.length`
- `0 <= nums[i] <= 10^9`
