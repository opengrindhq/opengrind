You are given two arrays of integers, `arr1` and `arr2`. An array is strictly increasing when every value is bigger than the one before it.

In one operation you pick an index `i` in `arr1` and an index `j` in `arr2`, and set `arr1[i]` to `arr2[j]`. You can do as many operations as you need.

Return the fewest operations that make `arr1` strictly increasing; that is `0` when it already is. If that cannot be done, return `-1`.

## Constraints

- `1 <= arr1.length, arr2.length <= 2000`
- `0 <= arr1[i], arr2[i] <= 10^9`
