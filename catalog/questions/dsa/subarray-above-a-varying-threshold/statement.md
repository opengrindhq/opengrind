You are given an array `nums` and an integer `threshold`. A subarray is a run of one or more neighbouring elements of `nums`.

A subarray of length `size` is good when every element `x` in it satisfies `x * size > threshold`. A product equal to the threshold is not enough.

Return the length of any good subarray. Several lengths may be right, and any one of them is accepted. If no subarray is good, return -1.

In the picture, is there a good subarray?

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`, and values may repeat
- `1 <= threshold <= 10^9`
