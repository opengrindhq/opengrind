## Pattern

Dynamic programming on a grid, keeping two numbers for each cell: the largest and the smallest product of any path into it.

## Key insight

Multiplying by a negative number turns the order of products round. The smallest can become the largest, so keep both ends. A product between them stays between them, so it can be forgotten.

## Questions that lead there

1. Show `question`. What does the other path multiply to, and which path wins?
2. How would you find the largest product with no cleverness at all? Show `all-paths`, then step through it.
3. The winning path was at -1 one cell before the finish. What turned it round?
4. How many paths would a 15 by 15 grid have? Is it hundreds, or millions?
5. Several paths meet in one cell. What do they share from there on?
6. What if each cell keeps only its largest product? Show `largest-only`, then step through it. Which number did we need back?
7. Here are three products into one cell, in order. What happens to the order when the next number is negative? Show `two-ends`, one stage at a time.
8. Which of the three can never win, whatever comes next?
9. So how many numbers does each cell keep, and how many products does it compare? Show `both-ends`, then step through it.
10. At the last cell, which table did the 36 come from?

## Traps

- **Keeping only the largest product.** Ask: "What does the next negative number do to the one you threw away?" Let them run `flip-trap`.
- **Reading a cell outside the grid as 0.** On one row, that 0 beats a negative product that is the only real one. Let them run `example-2`.
- **Taking the modulo inside the tables.** A remainder no longer shows which product is larger. Let them run `max-random-grid`.
- **Treating a largest product of zero as negative.** Zero is a real answer. Let them run `zero-on-every-path`.
- **Using 32-bit integers.** A path of 29 fours passes that range long before the end. Let them run `max-all-fours`.

## Prerequisites

- Walking a grid row by row.
- Working out a cell's answer from the cells above it and to its left.
- What multiplying by a negative number does to "larger" and "smaller".
