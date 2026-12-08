## Pattern

Reduce a two-dimensional problem to a one-dimensional one, then solve that with sorted running totals.

## Key insight

With two rows fixed, each column becomes one number, so a block is just a run of numbers. A run's total is the difference of two running totals. Keeping the earlier running totals sorted lets you find the best difference below a limit with one lookup per column.

## Questions that lead there

1. How many rectangles does a 100 by 100 grid have? Can you afford to check each one?
2. If you fix the top and bottom rows, what does each column become?
3. Once every column is one number, what does a run of columns total?
4. Can that total be written as a difference of two running totals?
5. For a new running total, which earlier one would you want, and what limits it?
6. How can you find that earlier total quickly?

## Traps

- **Only full-width strips.** Ask: "Does the best block have to span every column?" Let them run `tall-left-column`.
- **Checking only the largest run.** Ask: "If the largest run is above the limit, what else could fit?" Let them run `two-wide-row`.

## Prerequisites

- Running totals and difference of two running totals.
- Binary search in a sorted list.
- Reasoning about how many rectangles a grid has.
