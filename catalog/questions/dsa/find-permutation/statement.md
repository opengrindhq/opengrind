You are given a string `s` made only of the letters `I` and `D`. It describes a permutation of the numbers 1 to `n`, a list that holds each of them exactly once. The length of `s` is `n - 1`.

Each letter compares two neighbouring numbers. For every position `i` of `s`, counted from 0:

- `I` is a rise: the number at position `i + 1` is larger than the one at position `i`.
- `D` is a fall: the number at position `i + 1` is smaller than the one at position `i`.

Return the lexicographically smallest permutation that follows `s`. Compare two lists from the left: at the first position where they differ, the list with the smaller number is smaller. There is always an answer.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `s[i]` is either `I` or `D`.
