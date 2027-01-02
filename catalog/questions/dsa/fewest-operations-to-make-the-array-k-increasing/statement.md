You are given an array `arr` of `n` positive integers, indexed from 0, and a positive integer `k`.

The array is **K-increasing** when every value is at least the value `k` places before it. That is, `arr[i - k] <= arr[i]` for every `i` from `k` to `n - 1`. Equal values are fine, and the first `k` positions have nothing to satisfy.

<figure data-figure="question"></figure>

One operation replaces one element with any positive integer.

Return the fewest operations that make `arr` K-increasing. Return 0 if it already is.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= arr.length`
- `1 <= k <= arr.length`
