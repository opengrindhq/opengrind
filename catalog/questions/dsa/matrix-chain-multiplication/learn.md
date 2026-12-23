## Pattern

Interval dynamic programming. Solve every block of neighbouring matrices, shortest first. Build each longer block from two shorter ones and a last join.

## Key insight

Any grouping of two or more matrices ends with one last join. Its cost is the first size × the shared size × the last size, however each side was grouped. So each side is a smaller question of its own, and the block's cost is the best place for the last join.

## Questions that lead there

1. Show `question`. How many ways are there to group three matrices? What does each cost?
2. For the whole chain, we don't know which join comes first. What do we know about the last one?
3. How would you find the best place for the last join with no cleverness at all? Show `every-split`, then step through it.
4. At the last step, which blocks were asked for more than once?
5. How many different blocks can a chain of `n` matrices have?
6. Show `last-join` with only the sizes. If matrices 0 and 1 become one matrix, what size is it? Now step to the end.
7. Does the way a side was grouped change what the last join costs? What does that let us do with each side?
8. If you knew the cheapest cost of every shorter block, how would you price a longer one?
9. Which blocks can you solve first? Show `blocks`, then step through it. Before each step, ask which two cells will be read.
10. Would taking the cheapest join each time work? Show `cheapest-now`, then step through it. Which size did we need to keep?

## Traps

- **Multiplying in the given order.** Ask: "Does the order you were given always cost the least?" Let them run `left-to-right-trap`.
- **Taking the cheapest join first.** Ask: "Which size does that join use up, and who needed it?" Let them run `cheapest-pair-trap`.
- **Using the wrong last size.** The last matrix, j, ends at `dims[j + 1]`. Ask: "How many columns does the last matrix have?" Let them run `example-1`.
- **Filling the table row by row from the top.** Ask what the top right cell reads. The cells below it must be there first, so go from short blocks to long.
- **One matrix.** Ask: "What is the cost of a chain with nothing to join?" Let them run `example-2`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Recursion that tries every choice.
- Filling a table from small cases to large ones.
