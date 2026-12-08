You are given an array `arr` of `n` integers, indexed from 0.

For each index `i` from 0 to `n - 1`, the special sum at `i` is the sum of the first `i + 1` elements plus the sum of the last `n - i` elements. The two parts can share elements.

Return the smallest special sum over all indices `i`.

## Constraints

- `1 <= n <= 5000`
- `-500 <= arr[i] <= 499`
