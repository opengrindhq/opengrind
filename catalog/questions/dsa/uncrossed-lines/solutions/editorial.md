## Try every set of top numbers

Any set of lines is a shared subsequence: its numbers appear in the same order in both rows. So go through every subset of the top row, check whether it appears in the bottom row in order, and keep the largest one. This is correct, but there are 2^n subsets, so it is only practical for about twenty numbers: O(2^n · m) time, O(n) space.

## Fill the table row by row

Let `best[i][j]` be the answer for the first `i` top numbers and the first `j` bottom numbers. Look at the pair of last numbers, `top[i-1]` and `bottom[j-1]`:

- If they are equal, join them. The answer is one more than `best[i-1][j-1]`. Joining the matching pair is never worse than leaving both out.
- If they differ, neither can be on a line with the other. Take the better of `best[i-1][j]` and `best[i][j-1]`.

That is O(n · m) time. Each row only reads the row above, so one row of length m is enough: O(m) space.

Walk through the first example, top row `4, 7, 2, 9` and bottom row `2, 4, 9, 7`. Each row below is the best answer after the top numbers listed, for the bottom prefixes of length 0 to 4:

| Top numbers so far | 0 | 2 | 2, 4 | 2, 4, 9 | 2, 4, 9, 7 |
|---|---|---|---|---|---|
| none | 0 | 0 | 0 | 0 | 0 |
| 4 | 0 | 0 | 1 | 1 | 1 |
| 4, 7 | 0 | 0 | 1 | 1 | 2 |
| 4, 7, 2 | 0 | 1 | 1 | 1 | 2 |
| 4, 7, 2, 9 | 0 | 1 | 1 | 2 | 2 |

The last cell is 2, the answer.
