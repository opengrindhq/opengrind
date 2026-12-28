## Pattern

Greedy letters, then a check: build the only word that could be the answer, and rebuild its table with dynamic programming to see if it really is.

## Key insight

A number above 0 means the two positions hold the same letter, and a 0 means they don't. That fixes which positions match, so giving out the smallest unused letter from left to right gives the smallest candidate. The size of each number is tested afterwards: equal letters share 1 plus whatever the next two positions share.

## Questions that lead there

1. Show `question`. What does the number in row 0, column 2 say about the letters at positions 0 and 2? What does a 0 say?
2. How would you find the word with no cleverness at all? How many words is that?
3. Which positions does one row tell you about?
4. What letter should position 0 get, and who else must get it? Which letter should the next open position get?
5. Show `hand-out`, then step through it. Why can rows 2 and 3 be skipped?
6. Could any smaller word fit the same zeros?
7. Have we used every number in the table? Show `contradiction`, then step through it. Which two numbers does the word break?
8. If our word's table is wrong, could another word's table be right?
9. If two positions hold the same letter, how many letters do their suffixes share, given the count for the next two positions?
10. Which row must be filled first, then? Show `rebuild`, then step through it. Before each step, ask which cell will be blue.
11. Show `disagree`. Why can't any word have that last number?

## Traps

- **Returning the word without a check.** Ask whether every number was read. Let them run `linked-but-not-transitive`.
- **Checking only which numbers are zero.** The counts must match too. Ask how many letters the last position shares with itself. Let them run `diagonal-wrong`.
- **Checking only the upper half of the table.** Here that means the diagonal and everything right of it. Ask whether the input has to be the same on both sides of the diagonal. Let them run `asymmetric-table`.
- **Running out of letters.** Ask what comes after z. Let them run `twenty-seven-letters`.

## Prerequisites

- Reading a grid by row and column.
- What a suffix is, and what alphabetical order means.
- Filling a table where each cell uses one filled before it.
