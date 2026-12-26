You are given an array `nums` of positive integers.

Two values clash when their binary forms both have a `1` in the same place. In other words, their bitwise AND is not zero. For example, 6 is `0110` and 4 is `0100`, so they clash. 6 and 1 (`0001`) do not.

<figure data-figure="question"></figure>

A subarray is a run of neighbouring values. It is nice when no two values at different positions in it clash. A single value is always nice.

Return the length of the longest nice subarray.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
