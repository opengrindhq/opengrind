You are given a pattern made only of the letters `I` and `D`. Its length is n. Each letter describes the step between two neighbouring digits: `I` means the next digit is larger, and `D` means the next digit is smaller.

Build a string `num` of length n + 1 that follows the pattern. Use the digits `1` to `9`, and use each digit at most once. For every position `i`, the step from `num[i]` to `num[i + 1]` must match `pattern[i]`.

Return the smallest such string. Compare two strings character by character, as in a dictionary.

## Constraints

- `1 <= pattern.length <= 8`
- `pattern` contains only the letters `I` and `D`.
