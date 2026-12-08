You are given an array `values` of integers. Its length is always odd.

Repeat the following until only one element is left. Pick an element that has a neighbor on both sides, so the first and the last element can never be picked. Remove it, then merge its two neighbors into one element whose value is the sum of the two. The removed element is gone for good.

Return the largest value the final element can have.

## Constraints

- `3 <= values.length <= 99999`
- The length of `values` is odd
- `-10000 <= values[i] <= 10000`
