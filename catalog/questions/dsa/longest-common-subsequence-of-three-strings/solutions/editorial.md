## Checking every subsequence

Any shared subsequence is a subsequence of A, so one could list every subsequence of A and test each against B and C. A 100-letter string has far more subsequences than can be listed, so this is correct but hopeless at the limits: time grows as 2 to the power of n, with O(n) space per candidate.

## One table over three prefixes

Let cell (i, j, t) hold the answer for the first i letters of A, the first j letters of B and the first t letters of C. Look at the newest letter of each prefix: A[i-1], B[j-1] and C[t-1].

If all three are the same letter, it can end the shared subsequence. The cell is one more than the cell for the three shorter prefixes, (i-1, j-1, t-1).

If they are not all the same, at least one newest letter cannot be in the answer. Drop it: the cell is the best of the three cells one step back, (i-1, j, t), (i, j-1, t) and (i, j, t-1).

The answer is the last cell, (n, m, k). Each cell is constant work, so the time is O(n*m*k). The space is O(m*k) if only the previous layer of A is kept.

## Walkthrough

Take example-1: geek, eke and ele. The e at position 1 of geek lines up with the first e of eke and ele, and the e at position 2 lines up with their last e. Those matches build the answer 2. The only letter that appears in all three strings is e, so a shared string can only be made of e's. eke has just two e's, so nothing longer than 2 is shared and the last cell is 2.
