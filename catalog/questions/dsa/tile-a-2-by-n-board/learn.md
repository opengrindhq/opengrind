## Pattern

Count arrangements by how they end. Each ending leaves a smaller board, whose count is already known. When the board is too long to go column by column, join blocks that double in width.

## Key insight

The last column holds a vertical domino or ends a horizontal pair. So each count is the sum of the two counts before it. To go faster, cut the board anywhere: either nothing crosses the cut, or exactly one horizontal pair does. Four counts for a block are enough to join it to another, so a block can double in width on every pass.

## Questions that lead there

1. Show `question`. What are all the coverings of a board two columns wide? And three?
2. What can cover the last column? If a horizontal domino covers its top square, what must cover the one below? Show `last-column` one stage at a time.
3. What is left when you take the ending off? How many coverings does that part have?
4. How many coverings does a board with no columns have, and why isn't it zero? Show `one-more-column`, then step through it.
5. How many counts do you need to keep?
6. How long would this loop take on 10^15 columns?
7. Suppose you know the counts for two halves of a board. What can cross the cut between them? Show `cut-in-half`.
8. What must you know about a block when a pair has taken one of its end columns? Show `four-counts`.
9. If you can join a block to a copy of itself, how many passes reach 10^15 columns?
10. Which blocks make up five columns? Show `doubling`, then step through it.

## Traps

- **Covering two-column blocks on their own.** Ask if every covering of three columns is made that way. Let them run `three-columns`: it gives 2, not 3. Then show the picture of what two-column blocks leave out.
- **Zero for a board with no columns.** Ask what is left after a horizontal pair on two columns. Let them run `example-1`: it gives 1, not 2.
- **Forgetting the remainder.** Ask how big the count gets. Let them run `modulo-reached`: the count is 1134903170, so the answer is 134903163.
- **Counting only what doesn't cross the cut.** Ask what lies across the middle in the last stage of the picture of the board cut in half. Let them run `example-2`: it gives 1, not 8.
- **Products in 32 bits.** Ask how large a product of two remainders can be. Let them run `sixty-columns`.
- **Reading the number beside the answer.** Ask what the top right number of the table counts. Let them run `example-1`: it gives 1, not 2.

## Prerequisites

- A loop that carries two values from one pass to the next.
- Taking a remainder after each sum or product to keep numbers small.
- Writing a number as a sum of 1, 2, 4, 8 and so on.
