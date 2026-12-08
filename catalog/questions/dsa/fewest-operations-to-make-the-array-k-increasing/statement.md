Consider an array `arr` that holds `n` positive integers, indexed from 0, together with a positive integer `k`.

Call the array K-increasing when, for every position `i` from `k` up to `n - 1`, the value at `i - k` is at most the value at `i`. Each value must be at least the value sitting `k` places before it.

A single operation replaces one element with any positive integer you like. Return the fewest operations needed to turn `arr` into a K-increasing array.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= arr.length`
- `1 <= k <= arr.length`
