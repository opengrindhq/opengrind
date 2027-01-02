You are given two arrays of positive integers, `arr1` and `arr2`. Both have the same length `n`.

Pick one contiguous subarray from each array. A subarray is one or more neighbouring elements. The two subarrays must have the same length, but they can start at different positions.

The score of the pair is the bitwise OR of the first subarray plus the bitwise OR of the second. The bitwise OR of some numbers has a 1 in each binary place where at least one of them has a 1.

<figure data-figure="question"></figure>

Return the largest score possible.

## Constraints

- `1 <= n <= 10^5`
- `1 <= arr1[i], arr2[i] <= 10^9`
