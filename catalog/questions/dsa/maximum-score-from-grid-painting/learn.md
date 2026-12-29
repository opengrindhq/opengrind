## Pattern

Dynamic programming over columns, where the state is a pair of neighbouring heights.

## Key insight

A column's white cells score down to its taller neighbour. So its score depends on three heights, and two of them are enough to remember as we move right.

## Questions that lead there

1. Show `question`. If we paint the whole left column, which cells score? What did we give up?
2. Every move paints from the top. What can a column look like after many moves? Which one number describes it?
3. How many paintings is that for a grid 100 wide?
4. Show `who-scores` and go through its stages. When the left column is painted, what scores? When the right one goes further down, what is added? Does the cell with black on both sides score twice?
5. So which heights decide what one column scores?
6. Going from left to right, when can a column be scored for good? What must we still remember after that?
7. Show `settle`, then step through it. What do a box's row and column mean? Which boxes of the table before can lead to the green one? Why does only the top row of the last table count?
8. How much work is it to try every left height for every box?
9. Show `two-scans` and go through its stages. Why does each orange row repeat one number? Why does only the largest total before matter for the blue boxes?

## Traps

- **Looking only to the left.** A black cell on the right counts too. Let them run `right-neighbour`, where this gives 0.
- **Counting a cell twice.** A cell with black on both sides scores once. Let them run `example-2`, where counting twice gives 10.
- **Painting only whole columns.** Stopping partway can be better. Let them run `example-4`, where whole columns give 10.
- **Forgetting the right edge.** The answer comes from next height 0 only. Let them run `example-3`, where the largest number in the whole table is 9.
- **Keeping one left height for each height of this column.** The best left height depends on the right one, which isn't chosen yet. Let them run `big-random`, where this comes out too small.
- **Overflow.** Totals pass 32 bits. Let them run `big-full`.

## Prerequisites

- Filling a table where each answer comes from the one before.
- Prefix sums, to add up a run of cells in one step.
- Keeping a running maximum from either end of a list.
