A string made only of `(` and `)` is valid when its brackets can be paired up so that every `(` has a `)` after it, every pair is matched, and no two pairs cross.

You are given a bracket string `s` and a binary string `locked`, both of length `n`. Where `locked[i]` is `1`, the bracket `s[i]` cannot be changed. Where `locked[i]` is `0`, the bracket `s[i]` may be replaced by either `(` or `)`.

Return `true` if some choice of replacements makes `s` valid, and `false` otherwise.

## Constraints

- `n == s.length == locked.length`
- `1 <= n <= 10^5`
- `s[i]` is `(` or `)`
- `locked[i]` is `0` or `1`
