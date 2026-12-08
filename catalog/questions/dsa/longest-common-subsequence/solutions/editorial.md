## Try every subsequence

Each letter of the first word is either kept or dropped. Keeping some letters gives a candidate, and each candidate can be checked against the second word by walking through it once. Keep the longest candidate that passes. With m letters in the first word there are 2^m candidates, so this is O(2^m · n) time. It is correct but cannot finish for 1000 letters.

## Table of prefix answers

Let `best[i][j]` be the answer for the first `i` letters of `text1` and the first `j` letters of `text2`. Start with zeros on the top row and left column, since an empty word shares nothing.

For each pair of letters, there are two cases.

- The letters match. The shared sequence can end with this pair, so `best[i][j]` is `best[i-1][j-1] + 1`. Taking the pair is always safe: any shared sequence that skips one of these two letters can use the pair instead and be no shorter.
- The letters differ. They can't both be the last letter of the answer, so drop one. The answer is the larger of `best[i-1][j]` and `best[i][j-1]`.

Take `ocean` and `canoe`. Here is the table, with the row for each letter of `ocean` and the column for each letter of `canoe`:

| | (none) | c | a | n | o | e |
|---|---|---|---|---|---|---|
| (none) | 0 | 0 | 0 | 0 | 0 | 0 |
| o | 0 | 0 | 0 | 0 | 1 | 1 |
| c | 0 | 1 | 1 | 1 | 1 | 1 |
| e | 0 | 1 | 1 | 1 | 1 | 2 |
| a | 0 | 1 | 2 | 2 | 2 | 2 |
| n | 0 | 1 | 2 | 3 | 3 | 3 |

The bottom right cell is 3, for `can`.

Each cell depends only on cells above or to the left, so filling the table row by row works. There are m × n cells, so the time is O(m · n). Only the previous row is needed to fill the next one, so the extra space is O(n).
