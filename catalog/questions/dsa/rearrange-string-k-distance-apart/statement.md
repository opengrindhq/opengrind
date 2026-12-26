You are given a string `s` and an integer `k`. Reorder the letters of `s` so that equal letters are at least `k` places apart. If the same letter is at positions `i` and `j`, with `i < j`, then `j - i >= k`. Use each letter of `s` exactly once.

Return any arrangement that follows this rule. If there is none, return the empty string `""`.

<figure data-figure="question"></figure>

When `k` is 0 or 1, every arrangement follows the rule, including `s` itself.

## Constraints

- `1 <= s.length <= 3 * 10^5`
- `s` holds only lowercase English letters.
- `0 <= k <= s.length`
