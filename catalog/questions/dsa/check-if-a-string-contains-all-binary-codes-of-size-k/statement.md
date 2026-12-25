You are given a string `s` made only of the characters `0` and `1`, and an integer `k`. A binary code of length `k` is a string of exactly `k` characters, each `0` or `1`. There are 2^k of them.

<figure data-figure="question"></figure>

Return `true` if every one of these codes appears in `s` as `k` characters in a row, and `false` if any is missing. The places where two codes appear may overlap. `k` may be larger than the length of `s`.

## Constraints

- `1 <= s.length <= 5 * 10^5`
- `s[i]` is `'0'` or `'1'`.
- `1 <= k <= 20`
