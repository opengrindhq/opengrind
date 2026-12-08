## Try every pair of cut points

Any set of moves takes some number `l` of characters from the left and some number `r` from the right, and the two parts never overlap. With prefix counts, the letters collected for a pair `(l, r)` can be read in constant time. Trying all pairs costs `O(n^2)` time and `O(n)` space for the counts. It is correct, but at these limits the number of pairs is far too large.

## Grow and shrink the untaken middle

The characters you do not take stay in one unbroken block in the middle of the string. Suppose the whole string holds `t` copies of a letter and the block holds `c`; you took `t - c`. Collecting at least `k` means `t - c >= k`, which is `c <= t - k`. So a middle block is allowed exactly when it holds at most `total - k` copies of each of the three letters.

The moves are the characters outside the block, so the answer comes from the longest allowed block. Grow a window's right end one character at a time. When the new letter pushes its count over the allowance, move the left end forward until it is back under the limit. Every index enters and leaves the window once, so the scan is `O(n)` time and `O(1)` extra space. If any letter's total is below `k`, no block can work and the answer is `-1`.

Walk through `s = "abcba"` with `k = 1`. The totals are two `a`, two `b` and one `c`, so the allowances are one `a`, one `b` and zero `c`.

- The window starts empty. Adding `a` (position 0) gives one `a`; adding `b` (position 1) gives a length of 2.
- Adding `c` (position 2) breaks the allowance of zero. Moving the left end past positions 0, 1 and 2 empties the window.
- Adding `b` (position 3) gives length 1, then adding `a` (position 4) gives length 2.

The widest allowed block has length 2, so the answer is `5 - 2 = 3` minutes.
