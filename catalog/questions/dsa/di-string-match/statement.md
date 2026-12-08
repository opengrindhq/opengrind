You are given a string `s` made only of the letters `I` and `D`. Let its length be `n`.

Arrange the whole numbers from `0` to `n` into a list `perm` of `n + 1` entries, using each number exactly once. The list must follow the letters:

- If `s[i]` is `I`, then `perm[i]` is less than `perm[i + 1]`.
- If `s[i]` is `D`, then `perm[i]` is greater than `perm[i + 1]`.

Return any list that follows the letters.

## Constraints

- `1 <= s.length <= 10^5`
- Each character of `s` is `I` or `D`.
