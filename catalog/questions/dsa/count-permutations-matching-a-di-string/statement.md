You have a string `s` made only of the letters `I` and `D`. Its length is `n`.

Build a permutation of the `n + 1` numbers from `0` to `n`, using each number once. Each letter sets the order of one neighbouring pair. An `I` at position `i` means the number at position `i` is smaller than the number at position `i + 1`. A `D` at position `i` means it is bigger.

Count the permutations that satisfy every letter. Return that count modulo `10^9 + 7`.

## Constraints

- `1 <= length of s <= 200`
- Every character of `s` is `I` or `D`.
