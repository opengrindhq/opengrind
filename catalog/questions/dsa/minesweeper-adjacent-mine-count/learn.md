## Pattern

Work out each cell of a grid from the cells right around it. Two small loops give the steps in rows and columns, and a check keeps every read on the grid.

## Key insight

Everything that touches a cell is in one of the eight places around it, corners included. So each count needs at most eight looks, whatever the size of the grid. A place off the grid is skipped before it is read.

## Questions that lead there

1. Show `question`. Which mines does the green cell touch? Which of them does it touch only at a corner?
2. How would you find those mines with no cleverness at all? What would that cost on a grid of 300 by 300?
3. How far away can a mine be and still change this count?
4. Suppose we look up, down, left and right. Show `four-sides` and step to the first cell. What did it miss?
5. So how many places are there to look? How could two short loops visit them all?
6. Show `eight-places` and step to the first cell. Why are only three cells blue?
7. Step to the middle row, second column. How many places are inside the grid now, and how many mines are in them?
8. What happens at a mine? Why is nothing around it blue?
9. How many looks does the whole grid take, at most?

## Traps

- **Leaving out the corners.** Ask: "Which cells touch the top left cell?" Let them run `diagonal-corner`.
- **Reading off the grid.** In Python, row -1 is the last row, so a far mine gets counted with no error. Ask what the top left cell should hold, then let them run `corner-mine`.
- **Writing a count over a mine.** Ask: "What should a mine cell hold in the answer?" Let them run `lone-mine`.
- **Returning numbers.** Each count is a one-character string. Ask what type the returned grid holds, then let them run `example-1`.

## Prerequisites

- Two nested loops over a grid.
- Checking that a row and a column are on the grid before reading them.
- Turning a small number into its character.
