## Pattern

Choose a path through a grid, column by column, where each step can go up, straight or down by one row. The best total at each cell depends only on the previous column.

## Key insight

The best path ending at a cell is its own gold plus the best path ending at one of the three cells that can move into it. Once the best totals of one column are known, the next column needs nothing else, so the work is one table per column instead of every path.

## Questions that lead there

1. How many paths does one starting row have when there are 100 columns?
2. Which cells can move into a given cell in the next column?
3. If you knew the best total for every row in one column, could you find the next column from it?
4. What do you need to remember when you move to the next column?
5. Where does the answer come from once the last column is done?

## Traps

- **Taking the biggest next cell.** Ask whether a small step now can open a bigger path. Let them run `greedy-trap`.
- **Only moving straight right.** Ask which moves the statement allows from each row. Let them run `one-step-trap`.
- **Starting in the top row only.** Ask which rows the miner may start in. Let them run `one-column-tall`.
- **Missing the row bounds.** At the top and bottom edges, one of the three neighbours doesn't exist. Let them run `tall-narrow`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Seeing a path as a sequence of choices, and trying a brute force first.
