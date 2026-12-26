## Pattern

Swap a double loop for one loop, by adding up a repeating row with a formula.

## Key insight

For a fixed i, the remainders j mod i count from 0 to i - 1, then start again. Each full block adds the same amount, and what follows the last one is the leftover, 0 to r. So q = n // i and r = n mod i settle the whole row without visiting its cells.

## Questions that lead there

1. Show `question`. What do the two numbers in a cell stand for? What do all nine cells add up to?
2. How would you add up every pair with no cleverness at all? Show `every-pair`, then step through it.
3. How many cells is that when n is 200,000?
4. Show `halves`, the first stage. What does a pair with i = j add, and why?
5. Where else in the grid does the pair in row 2, column 5 appear? Show the next stage. How much of the grid do we need?
6. In row 2, right of the diagonal, why is the first remainder always 2? Show the last stage. What do those first remainders add up to?
7. Only the second remainders are left. Show `one-row`, the first stage. What do you notice in the lower line?
8. What does one block add up to, and how many of them count? Show the next stage.
9. What is left after the last full block, and where does it stop? Show the last stage.
10. Can you now work out row 2 of n = 5 without looking at its cells? Show `row-sums`, then step through it.
11. Show `dropped-leftover`, then step through it. Which row goes wrong first, and why was row 1 still right?

## Traps

- **Forgetting the leftover.** Ask which values of j come after the last full block. Let them run `five-trap`, where this gives 42, not 52.
- **Counting q full blocks, not q - 1.** Ask which values of j the first block covers. Let them run `pair-two`, where this gives 4, not 2.
- **Forgetting to double.** Ask whether the pair in row 3, column 2 has been counted. Let them run `example-2`, where this gives 12, not 24.
- **32-bit integers.** In C++ or Java, ask how large i × (n - i) gets. Let them run `max-n`.

## Prerequisites

- Remainders and whole-number division.
- Adding up 0 to k as k × (k + 1) / 2.
- Reducing a large total modulo 10^9 + 7.
