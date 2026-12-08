You are given two integer arrays `x` and `y` of the same length. Each index `i` has an x-value `x[i]` and a y-value `y[i]`.

Choose three different indices so that their three x-values are pairwise distinct. Add up the three y-values at those indices. Return the largest sum you can get.

If there are fewer than three distinct x-values in the array, no valid choice exists, so return -1.

## Constraints

- `1 <= x.length == y.length <= 10^5`
- `-10^4 <= x[i], y[i] <= 10^4`
