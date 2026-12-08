You are given a binary string `s` that holds only the characters `0` and `1`, plus a whole number `k`.

Pick one stretch of exactly `k` consecutive characters of `s`, anywhere along it. Every `0` that falls inside the stretch becomes a `1`. Characters outside the stretch keep their values.

Return the length of the longest block of `1`s that can appear in the string after this single edit.

## Constraints

- `1 <= k <= s.length <= 10^5`
- `s` contains only the characters `0` and `1`.