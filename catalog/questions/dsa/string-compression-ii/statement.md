Run-length encoding writes each run of equal letters as the letter followed by the length of the run. A run of one letter is written as the letter alone, with no count. So `ggg` is written `g3`, `zzzzzzzzzz` (ten letters) is written `z10`, and `abb` is written `ab2`.

You are given a string `s` and an integer `k`. You may delete at most `k` letters from `s`, anywhere in it. The letters left keep their order, and equal letters that become neighbours count as one run.

<figure data-figure="question"></figure>

Return the smallest possible length of the encoded text. If every letter is deleted, the length is 0.

## Constraints

- `s` has 1 to 100 letters, all lowercase English letters from a to z.
- `k` is an integer from 0 to the length of `s`.
