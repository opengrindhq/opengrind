## Pattern

Prefix sums along every direction a line can run, with a search over sides from the largest down.

## Key insight

A block only needs the totals of its lines, and any line's total is one stored total minus another. Trying the largest side first makes the first success the answer.

## Questions that lead there

1. Show `question`. Which lines of the green block must agree, and how many are there?
2. How would you test one block with no cleverness at all? Which side would you try first, and why?
3. Show `every-line`, then step through it. At each red total, ask whether the rest still matter.
4. Two blocks side by side share most of their cells. What work are we doing twice?
5. Suppose you know the sum of everything before each place in a row. How do you get the sum of the part inside a block? Show `stored-rows`, then step through it.
6. Show `two-reads`. Before each step, ask which two entries give the row's sum. Then ask the same for the column.
7. Which lines still have no stored totals? Show `stored-diagonals`. Which entry does each new one build on?
8. How many subtractions does a block of side `k` need now?
9. Show `largest-first`, then step through it. When it stops, ask why the blank blocks don't matter.
10. What is the answer when no block of side 2 or more is magic?

## Traps

- **Checking only one diagonal.** Ask: "Which lines have you not compared yet?" Let them run `anti-diagonal-off`.
- **Growing the side and stopping at the first failure.** Ask whether a magic square must have a smaller one inside it. Let them run `example-1`.
- **Returning 0 when no larger block works.** Ask what a single cell counts as. Let them run `example-2`.
- **Stopping the block loops one short.** Ask where the last block of a side starts. Let them run `example-4`, where the magic block touches the bottom edge.

## Prerequisites

- Reading a grid by row and column.
- Storing the sum of everything before each place in a list, and subtracting two of those sums.
