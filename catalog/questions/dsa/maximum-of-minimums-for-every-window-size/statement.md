You are given an array `arr` of `N` integers. For each window size `k` from 1 to `N`, look at every block of `k` consecutive values in `arr`, take the smallest value in each block, and then take the largest of those smallest values.

Return a list of `N` values. The value at position `k - 1` is the answer for window size `k`.

## Constraints

- `1 <= N <= 10^4`, where `N` is the length of `arr`
- `-10^9 <= arr[i] <= 10^9`
