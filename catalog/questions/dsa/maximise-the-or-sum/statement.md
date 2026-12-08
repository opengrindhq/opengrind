You are given two arrays of positive integers, `arr1` and `arr2`. Both have the same length `n`.

Pick one contiguous subarray from `arr1` and one contiguous subarray from `arr2`. A subarray is a run of neighbouring elements taken from one array. The two subarrays must have the same length.

The score of a pair of subarrays is the bitwise OR of the subarray from `arr1` plus the bitwise OR of the subarray from `arr2`.

Return the largest score possible.

## Constraints

- `1 <= n <= 10^5`
- `1 <= arr1[i] <= 10^9` and `1 <= arr2[i] <= 10^9`
- Both arrays have length `n`.
