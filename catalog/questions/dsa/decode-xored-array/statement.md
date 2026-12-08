A secret sequence of non-negative integers was transformed into an array `encoded`. Each entry `encoded[i]` was produced by taking the bitwise XOR of two neighboring elements, `arr[i] ^ arr[i + 1]`.

You are provided with `encoded` and the initial value `first = arr[0]`.

Reconstruct and return the original sequence `arr`, which has length `encoded.length + 1`.

## Constraints

- `1 <= encoded.length <= 9999`
- `0 <= encoded[i] <= 10^5`
- `0 <= first <= 10^5`
