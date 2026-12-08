You are given a string `s` made only of `(` and `)`. It is balanced: every `(` has a matching `)`, and the pairs nest properly.

Read `s` from left to right and cut it into blocks. A cut comes right after each point where every bracket read so far has been closed. Each block then starts with one `(` and ends with the `)` that closes it.

For every block, drop that first `(` and that last `)`, and keep everything in between. Return the blocks' remaining characters joined in their original order. If nothing remains, return the empty string.

## Constraints

- `1 <= s.length <= 10^5`
- `s` is a balanced string made only of `(` and `)`.
