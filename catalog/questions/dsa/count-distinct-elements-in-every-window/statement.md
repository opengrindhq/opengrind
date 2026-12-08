Given an integer array `arr` of size `n` and an integer `k`, count the distinct values in every sub-array of size `k`.

A sub-array is a run of neighbouring entries, so the sub-arrays of size `k` start at indices 0 through `n - k`.

Return an integer array `count` of `n - k + 1` integers. `count[i]` is the number of distinct values in the sub-array of size `k` that starts at index `i`.

## Constraints

- `1 <= n <= 10^4`
- `1 <= k <= n`
- `-10^9 <= arr[i] <= 10^9`
