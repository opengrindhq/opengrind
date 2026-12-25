You are given an array of integers, `arr`. A subarray is one or more values that sit next to each other in `arr`.

A subarray is fixable if you can change at most one of its values, to any integer you like, so that it becomes strictly increasing: each value is above the one before it. The new value may be negative, or larger than any value in `arr`. A subarray that is already strictly increasing needs no change, so it is fixable too.

Return the length of the longest fixable subarray.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^9`
