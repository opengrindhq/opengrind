A list `perm` holds each whole number from 1 to `n` exactly once, in some order. The length `n` is odd.

Someone made a second list, `encoded`, from `perm`. It has length `n - 1`, and `encoded[i]` is the bitwise XOR of `perm[i]` and `perm[i + 1]`.

Given `encoded`, return `perm`. The answer is guaranteed to exist, and it is the only list that could have produced `encoded`.

## Constraints

- `3 <= n < 10^5`, and `n` is odd
- `encoded.length == n - 1`
