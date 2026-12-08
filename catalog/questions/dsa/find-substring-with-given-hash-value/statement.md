The hash of a string `t` of length `k` uses a base `p` and a modulus `m`. Give the first character weight `p^0`, the second weight `p^1`, and so on up to weight `p^(k-1)` for the last. Each letter counts as its place in the alphabet, so `a` is 1 and `z` is 26. Multiply each letter's value by its weight, add the results, and take the remainder after dividing by `m`.

Given a string `s`, a base `power`, a modulus `modulo`, a length `k`, and a target `hash_value`, return the first substring of `s` with length `k` whose hash equals `hash_value`. The substring that starts earliest counts as first. The test cases are built so that such a substring always exists.

A substring is a run of consecutive characters inside `s`.

## Constraints

- `1 <= k <= s.length <= 2 * 10^4`
- `1 <= power, modulo <= 10^9`
- `0 <= hash_value < modulo`
- `s` consists of lowercase English letters only.
