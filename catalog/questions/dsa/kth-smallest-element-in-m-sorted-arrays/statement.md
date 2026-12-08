You are given several arrays of integers. Each array is sorted in non-decreasing order (equal neighbours are allowed). Together the arrays hold N values.

Treat all of the values as one collection. Return the Kth smallest value in it, counting from 1. A value that appears twice counts twice, so in 2, 2, 3 the second smallest value is 2.

## Constraints

- `1 <= arrays.length <= 1000`
- `1 <= arrays[i].length`, and each array is sorted in non-decreasing order
- `N` is the total number of values, `N <= 100000`
- `-10^9 <= each value <= 10^9`
- `1 <= k <= N`
