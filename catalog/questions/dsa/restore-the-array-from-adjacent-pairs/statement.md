There is an array `nums` of `n` distinct integers. You have lost the array, but you still know which values sat next to each other in it.

You are given `adjacent_pairs`, a list of `n - 1` pairs `[u, v]`. Each pair means that `u` and `v` were neighbours in `nums`. A pair can list its two values in either order, and the pairs can come in any order.

Rebuild `nums`. An array can be read from either end, so the answer is not always unique. Return the version that starts with the smaller of its two end values.

## Constraints

- `2 <= n <= 10^5`, where `n` is the length of `nums`
- `adjacent_pairs.length == n - 1` and each pair has exactly two values
- `-10^5 <= nums[i] <= 10^5` for every value in `nums` and in the pairs
- `adjacent_pairs` comes from some valid array `nums` of distinct values
