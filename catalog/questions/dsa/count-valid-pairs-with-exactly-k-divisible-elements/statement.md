Given an array `arr` of integers and integers `k` and `x`, count the pairs of positions (i, j) with i < j and `arr[i] <= arr[j]`. A pair is valid when the closed interval from `arr[i]` to `arr[j]` contains exactly `k` elements of `arr` that are divisible by `x`.

Every element of `arr` counts toward the interval, whatever its position. Both endpoints count too.

Return the number of valid pairs.

## Constraints

- `1 <= arr.length <= 1000`
- `1 <= arr[i] <= 10000`
- `0 <= k <= arr.length`
- `1 <= x <= 10000`
