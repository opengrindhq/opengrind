You are given a string `s` of brackets, `(` and `)`. It is balanced: every `(` has a matching `)` after it, and pairs nest properly.

Read `s` from left to right. Each time every bracket read so far has been closed, a **block** ends, and the next one starts right after it. So `()(())` has two blocks: `()` and `(())`.

<figure data-figure="question"></figure>

Remove the first and last bracket of every block. Return the brackets that are left, joined in their original order. If nothing is left, return the empty string.

## Constraints

- `2 <= s.length <= 10^5`
- `s` is a balanced string made only of `(` and `)`.
