You are given a string `s` and an integer `k`. Reorder the letters of `s` so that two equal letters always sit at least `k` positions apart: for positions `i < j` that hold the same letter, `j - i >= k` must hold. Each letter of `s` is used exactly once.

Return one such rearrangement. Any valid rearrangement is accepted. If no rearrangement meets the rule, return the empty string `""`.

## Constraints

- `1 <= s.length <= 3 * 10^5`
- `s` consists of lowercase English letters only.
- `0 <= k <= s.length`
