## Pattern

Precompute running totals once, so that each query becomes a fixed number of lookups.

## Key insight

Once you know the total of everything above and to the left of every cell, any rectangle is one big corner total with the parts that stick out taken away. The two strips that are taken away overlap in one corner, which is taken away twice, so it has to be added back once.

## Questions that lead there

1. What does one query cost if you add the cells each time? What if there are 10,000 queries?
2. Pick one cell. What could you store about it that helps every rectangle reaching that cell?
3. How could a rectangle be written as one big region minus the parts that stick out?
4. Which cell gets removed twice in that subtraction?
5. What happens along the top row and the left column, where nothing lies above or to the left?

## Traps

- **Forgetting the overlap corner.** Ask: "Which cell did you take away twice?" Let them run `square-corner-trap`.
- **Mixing up rows and columns.** Ask: "Which index runs down the grid, and which runs across?" Let them run `two-by-three-swap`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Counting an overlap once when two regions share a part.
