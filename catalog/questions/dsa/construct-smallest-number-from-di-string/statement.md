You are given a string `pattern` made only of the letters `I` and `D`. Its length is n. Each letter compares two neighbouring digits: `I` means the next digit is larger, and `D` means the next digit is smaller.

Build a string `num` of n + 1 digits that follows the pattern. For every position `i` of `pattern`, counted from 0, the step from `num[i]` to `num[i + 1]` must match `pattern[i]`. Use only the digits `1` to `9`, each at most once.

Return the smallest such string. Compare two strings from the left: at the first position where they differ, the smaller digit wins. There is always an answer.

<figure data-figure="question"></figure>

## Constraints

- `1 <= pattern.length <= 8`
- `pattern` contains only the letters `I` and `D`.
