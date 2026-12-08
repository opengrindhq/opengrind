You are given an array `arr` of integers, sorted in non-decreasing order, and a number `x`.

Choose two different positions in `arr`. Their values form a pair, and the pair's sum is the sum of those two values. Return the pair whose sum is closest to `x`, meaning the smallest absolute difference between the sum and `x`. Return the two values as a list with the smaller one first. If several pairs are equally close, return any one of them.

## Constraints

- `2 <= len(arr) <= 10^5`
- `-10^6 <= arr[i] <= 10^6`
- `arr` is sorted in non-decreasing order
- `-2 * 10^6 <= x <= 2 * 10^6`
