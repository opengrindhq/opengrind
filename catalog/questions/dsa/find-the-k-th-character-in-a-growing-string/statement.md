Begin with the word `a`. Two inputs arrive: a positive integer `k`, and a list `operations` of 0s and 1s. Apply the operations in order to the word:

- For a `0`, append a copy of the word to the end of itself.
- For a `1`, shift every letter of the word one step forward in the alphabet, with `z` wrapping around to `a`, and append that shifted copy to the word.

Return the `k`-th letter of the final word. Positions start at 1. The final word always has at least `k` letters.

## Constraints

- `1 <= k <= 10^14`
- `1 <= operations.length <= 100`
- Each entry of `operations` is 0 or 1.
- The final word has at least `k` letters.
