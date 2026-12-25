You are given a string `s` of `n` letters. Each letter is `I` (increase) or `D` (decrease).

Arrange the numbers from `0` to `n` into a list `perm`, using each number exactly once. The list has `n + 1` entries, so there is one letter for each pair of neighbours:

- If `s[i]` is `I`, then `perm[i]` is less than `perm[i + 1]`.
- If `s[i]` is `D`, then `perm[i]` is greater than `perm[i + 1]`.

<figure data-figure="question"></figure>

Return any list that follows the letters. There is always at least one.

## Constraints

- `1 <= s.length <= 10^5`
- Each character of `s` is `I` or `D`.
