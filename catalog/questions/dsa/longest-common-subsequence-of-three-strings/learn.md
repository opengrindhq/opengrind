## Pattern

Dynamic programming over three strings: a cell for every choice of three beginnings, one from each string, filled from the shortest up.

## Key insight

Look at the last letter of each beginning. If all three match, the shared string can end with that letter, so the answer is one more than the answer without it in all three. If they don't all match, at least one of them goes unused. Drop A's, B's or C's last letter, and keep the largest of those three answers.

## Questions that lead there

1. Show `question`. Which letters can be read, in order, in all three strings?
2. If you tried every way to keep letters of A, how many ways are there for 100 letters?
3. Suppose you can solve this for two strings. Could you solve each pair and take the smallest answer? Show `pairs`, one pair at a time.
4. Why can't the three pair answers be combined?
5. Now look only at the last letter of each string. If all three match, could a longest answer end with it? What is left to solve?
6. If they don't all match, can all three be the end of the shared string? Which smaller questions are left?
7. So what should one cell hold, and which cells does it read?
8. Show `layers`, then step through it. Before each step, ask whether all three letters match and which cells the value can come from.
9. At the end, which cell holds the answer? Which grids does the last one still need?
10. How many cells are there for three strings of length 100?

## Traps

- **Forgetting the third string.** Ask whether every letter A and B share must also be in C, in the same order. Let them run `forget-third-trap`.
- **Taking the smallest pair answer.** Ask whether the three pairs agree on one shared string. Let them run `min-pairwise-trap`.
- **Comparing only two of the letters.** Ask what happens when A and C agree but B does not. Let them run `single-no-match`.
- **Reading only two cells when the letters don't match.** Ask which of the three letters might be the unused one. Let them run `example-1`.

## Prerequisites

- The longest common subsequence of two strings, and its table.
- Nested loops, and a table filled one row at a time.
