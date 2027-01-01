You have a string `s` of `n` letters. Every letter is `I` or `D`.

Put the `n + 1` numbers from `0` to `n` in a row, using each number once. Each letter compares two neighbours:

- If `s[i]` is `I` (increase), the number at position `i` is smaller than the number at position `i + 1`.
- If `s[i]` is `D` (decrease), the number at position `i` is larger than the number at position `i + 1`.

<figure data-figure="question"></figure>

Count the permutations that satisfy every letter. Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= length of s <= 200`
- Every character of `s` is `I` or `D`.
