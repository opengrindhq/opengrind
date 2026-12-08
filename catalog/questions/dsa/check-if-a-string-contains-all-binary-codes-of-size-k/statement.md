You are given a string `s` made only of the characters `0` and `1`, and an integer `k`. A binary code of length `k` is any string of exactly `k` characters, each `0` or `1`.

Answer `true` only if each of the 2^k codes of length `k` occurs inside `s` as a block of consecutive characters. Otherwise answer `false`.

## Constraints

- `1 <= s.length <= 5 * 10^5`
- `s[i]` is `'0'` or `'1'`.
- `1 <= k <= 20`
