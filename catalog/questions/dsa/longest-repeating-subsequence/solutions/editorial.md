## Try every pair of choices

Give each copy its own pointer. At each step there are up to three moves: skip a letter in the first copy, skip a letter in the second copy, or, when both pointers sit on equal letters at different indexes, count that letter and move both pointers on. The answer is the best total over all of these paths.

This is correct, because every pair of copies is one such path. But the same pair of pointers is reached again and again, so the number of paths grows exponentially with the length of the text. At 100 letters it cannot finish.

## Table over pairs of prefixes

Let `best[i][j]` be the answer when one copy may use the first `i` letters and the other copy may use the first `j` letters. Then:

- If letter `i` and letter `j` are equal and their indexes differ, `best[i][j]` is `best[i-1][j-1] + 1`.
- Otherwise, it is the larger of `best[i-1][j]` and `best[i][j-1]`.

The answer is the corner, `best[n][n]`. Time is O(n^2) and space is O(n^2), at most 10,000 cells for 100 letters.

Walk through `AAAA`. The cell `best[1][2]` is 1, because the letters at indexes 0 and 1 match. Then `best[2][3]` is 2 and `best[3][4]` is 3. The corner `best[4][4]` sits on the diagonal, where both indexes are the same, so it cannot add one. It takes its larger neighbour, which is 3.
