## Pattern

Give every cell of a grid one number, its position in reading order, and use it to move between grids of different widths.

## Key insight

A number's position in reading order is the same in both grids. Divide the position by a grid's column count: the whole part is the row, and the remainder is the column.

## Questions that lead there

1. Show `question`. Read each grid one row at a time. What do you notice?
2. How many cells does each grid have? When can the new grid not be filled exactly, and what do you return then?
3. The 60 changes its row and column. What about it stays the same?
4. Count positions from 0. How many numbers come before position 4?
5. In a grid with 3 columns, how many full rows do those numbers make, and how many are left over? So where does position 4 go?
6. Which two operations give you those two answers for any position?
7. How do you find the same position in the original grid? Which column count do you use?
8. Show `walk`, then step through it. What happens to the new row each time the new column starts again at 0?
9. Can two positions land in the same cell? How would you get the position back from a row and a column?
10. What if you read down the columns? Show `down-the-columns`, then step through it.
11. How much work is this, and how much memory?

## Traps

- **Reading down the columns.** The shape comes out right and the order wrong. Ask which number comes right after the 2 in the new grid. Let them run `column-major-trap`.
- **Dropping numbers.** Asking only whether there are enough numbers loses the extra ones. Ask what becomes of them. Let them run `short-count-trap`.
- **Building a grid that can't be filled.** Without the count check, some cells never get a number. Ask whether one number can fill two cells. Let them run `one-cell-too-big`.
- **Using the wrong column count.** Dividing by the original's column count to find the new place runs off the end of a row. Let them run `wide-to-square`.

## Prerequisites

- Grids as lists of rows, read and written by row and column.
- Whole-number division and remainder.
