A list `perm` holds each whole number from 1 to `n` exactly once, in some order. The length `n` is odd.

You don't get `perm`. You get `encoded`, made from its neighbours: each value `encoded[i]` is `perm[i] ^ perm[i + 1]`. So `encoded` has `n - 1` values.

Here `^` is bitwise XOR: each bit (binary digit) of the result is `1` where the two bits differ, and `0` where they are the same.

<figure data-figure="question"></figure>

Return `perm`. Exactly one list fits any input you are given.

## Constraints

- `3 <= n < 10^5`, and `n` is odd
- `encoded.length == n - 1`
