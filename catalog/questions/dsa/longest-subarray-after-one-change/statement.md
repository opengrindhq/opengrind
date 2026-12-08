A list of whole numbers, `arr`, is given. A subarray is a run of neighbouring values taken from `arr`, at least one value long.

A subarray is fixable if you can change at most one of its values to any integer (negative or very large values are allowed) so that the subarray becomes strictly increasing from left to right. A subarray that is already strictly increasing is fixable with no change at all.

Return the length of the longest fixable subarray.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^9`
