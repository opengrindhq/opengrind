Run-length encoding shortens a string by writing each run of equal letters as the letter followed by the length of the run. A run of one letter is written as the letter alone, with no count. For example, `zzzzzzzzzz` (ten copies of `z`) is written `z10`, and `ggg` is written `g3`. The encoded text is the pieces written one after another.

You are handed a word `s` and a budget `k`. Up to `k` of its letters may be removed. Deleting letters can join neighbouring letters into a longer run, and the remaining letters keep their order. Return the smallest possible length of the encoded text after deleting at most `k` letters. If every letter is deleted, the encoded text is empty and its length is 0.

## Constraints

- The string `s` has at least one and at most 100 letters.
- `k` is zero or more, and at most the number of letters in `s`.
- Every letter of `s` is a lowercase English letter from a to z.
