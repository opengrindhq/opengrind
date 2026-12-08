You are given a string `s` made only of the characters `I` and `D`. Its length is `n - 1`, so it describes a permutation of the numbers 1 to `n`.

Character `i` of `s`, counting from 0, says how the numbers at positions `i` and `i + 1` of the permutation compare. `I` means the number at position `i` is smaller than the one after it. `D` means it is larger.

Return the lexicographically smallest permutation of 1 to `n` that follows `s`. A list is smaller than another when, at the first position where they differ, its number is smaller.

## Constraints

- `1 <= s.length <= 10^5`
- `s[i]` is either `I` or `D`.
