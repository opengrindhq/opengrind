You have a word `word` and a number `k` that divides the length of `word`. Cut the word into blocks of `k` letters: block 0 is the first `k` letters, block 1 is the next `k` letters, and so on.

In one operation you pick two blocks, `i` and `j`, and copy the letters of block `j` over block `i`. Block `j` itself does not change.

A word is k-periodic when one string of length `k` repeats to make it up. Equivalently, every block is the same as every other block.

Return the fewest operations that make `word` k-periodic.

## Constraints

- `1 <= word.length <= 10^5`
- `1 <= k <= word.length`
- `k` divides `word.length`
- `word` has only lowercase English letters.
