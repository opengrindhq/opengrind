You are given two arrays of integers, `arr1` and `arr2`. An array is strictly increasing when every value is bigger than the one before it.

In one operation, you change one value of `arr1`: pick an index `i` in `arr1` and an index `j` in `arr2`, and set `arr1[i]` to `arr2[j]`. `arr2` stays as it is, so its values can be used again. Values may repeat in both arrays, and `arr2` may be in any order.

<figure data-figure="question"></figure>

Return the fewest operations that make `arr1` strictly increasing, or `0` if it already is. If it can't be done, return `-1`.

## Constraints

- `1 <= arr1.length, arr2.length <= 2000`
- `0 <= arr1[i], arr2[i] <= 10^9`
