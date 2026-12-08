## Pattern

A grid that changes, with rectangle sums that must stay quick. Keep the totals in a structure that both a change and a query can work with in a few steps.

## Key insight

A rectangle sum is four corner totals added and subtracted. One changed cell affects only some of those totals, and an index shaped like a tree lets both a change and a read touch about log steps in each direction.

## Questions that lead there

1. If you recount the rectangle on every query, how many cells is that for thousands of queries?
2. With running totals from the top left corner, which totals change when one cell changes?
3. What do the four corner totals give you for a rectangle, and which of them are subtracted?
4. Could each stored total cover a block whose size is a power of two, so that a change touches only a few blocks?
5. In a 200 by 200 grid, about how many totals does one change touch in each structure?

## Traps

- **Fixing one total.** Ask: "After you change one cell, which other totals still hold the old value?" Let them run `update-corner-trap`.
- **Adding instead of setting.** Ask what the update method promises about the cell's old value. Let them run `same-cell-set-not-add`.

## Prerequisites

- Prefix sums in one dimension, and why a range is one total minus another.
- Inclusion and exclusion over a rectangle: four corners, two subtracted and one added back.
