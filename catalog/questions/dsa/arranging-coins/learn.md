## Pattern

Find the largest row count that still fits, by peeling rows off or by searching over the count.

## Key insight

If k complete rows fit, every smaller count fits too. So the answer is the last count that still fits, and a row that uses up every coin still counts.

## Questions that lead there

1. How many coins do rows 1 to k need together? Write that as a formula.
2. Placing coins one at a time works. How many steps is that for a billion coins?
3. Can you take whole rows off the pile instead, and how many rows can that take?
4. If you test a count of rows, which way do you move when it fits? When it does not?
5. What happens to the answer when the coins exactly fill the last row?

## Traps

- **Strict comparison.** A row that uses every remaining coin is still complete. Let them run `exact-fit-trap`.
- **Square root of twice the coins.** It rounds the wrong way for many counts. Let them run `two-coins-trap`.

## Prerequisites

- Loops and integer arithmetic.
- Binary search on a sorted range of answers, at least as an idea.
