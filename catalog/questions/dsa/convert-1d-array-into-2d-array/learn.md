## Pattern

Compare two counts, then use index arithmetic: work out where each row starts in the list.

## Key insight

The `i` rows above row `i` use `n` elements each. So row `i` starts at position `i × n` and stops just before the next row's start. If the list has exactly `m × n` elements, these cuts use every element once.

## Questions that lead there

1. Show `question`. How many cells does the grid have, and how many elements are in the list?
2. What should happen when those two counts differ?
3. How would you fill the grid one element at a time? What would you have to keep track of?
4. Look at one finished row. Where were its elements in the list?
5. At which position does row 0 start? Row 1? Row 2?
6. How many elements come before row `i`? So where does it start, and where does it stop?
7. Show `cut`, then step through it. Can an element be skipped, or used twice? Why not?
8. What does asking only for "enough elements" let through? Show `left-out`, then step through it.
9. Which elements belong in the top row? Show `down-columns`, then step through it.
10. How much work is this, and how much memory? Did cutting whole rows save any copying?

## Traps

- **Asking only for enough elements.** A longer list then gives a full grid and drops the rest. Ask what happens to the last element. Let them run `extra-element`.
- **Filling down the columns.** Ask which elements the top row must hold. Let them run `square-grid`. A grid with one row or one column hides this mistake.
- **Stopping in the wrong place.** A row that takes one element too many or too few breaks the grid. Ask where the next row starts. Let them run `two-by-four`.
- **Multiplying by the number of rows.** Each row start is a multiple of the row length, not of the row count. A square grid hides this one, because both are equal there. Let them run `two-by-four`.

## Prerequisites

- Lists, and positions that start at 0.
- Copying part of a list by its start and end positions.
- A grid as a list of rows.
