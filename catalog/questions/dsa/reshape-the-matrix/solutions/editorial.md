## Walk the cells once, placing each in the new grid

A number's row and column both change when the grid changes shape. In the fourth example, 60 moves from row 1, column 1 to row 1, column 0. So we need something about each number that stays the same.

First, check that the reshape is possible. The original has `m × n` numbers and the new grid has `r × c` cells. If the two counts differ, return `mat`.

Now count the numbers in reading order, starting from 0. In the fourth example, 40 is at position 0, 10 is at position 1, and 50 is at position 5. The new grid keeps the reading order, so **a number's position never changes**.

The position is enough to find the number's place in a grid of any width. Take position 4 in a grid with 3 columns. Four numbers come before it. They fill one row of 3, with 1 number left over. So it belongs in row 1, column 1.

That is a division: `4 ÷ 3` is 1, remainder 1. The whole part gives the row, and the remainder gives the column. The original grid follows the same rule with its own width:

- in `mat`, position `index` is at row `index // n`, column `index % n`
- in the new grid, it is at row `index // c`, column `index % c`

The picture below runs this on the fourth example. Watch the two lower rows of cells: the new column counts 0, 1, 2 and starts again, and each time the new row goes up by one.

<figure data-figure="walk"></figure>

### Why it's correct

Two positions can't share a cell. A cell's row and column lead back to just one position, `row × c + col`. So no number is overwritten.

The counts are equal, so every position from 0 to `m × n - 1` falls inside the new grid, and every cell gets a number.

### The traps

The order matters as much as the shape. The code below reads down the columns instead of along the rows. Its result has the right size and the right numbers, in the wrong places.

<figure data-figure="down-the-columns"></figure>

The test `column-major-trap` catches it.

Another trap is to skip the exact count check. With four numbers and a grid of two cells, `short-count-trap` expects the original back. Code that only asks "are there enough numbers?" drops the last two.

The third is to mix up the two widths. Each division uses the column count of its own grid: `n` to read, `c` to write. Dividing by the row count is wrong too, but a square grid hides it.

### Cost

Each number is read and written once, so the time is O(m × n). The new grid holds the same `m × n` numbers, so the space is O(m × n). When the counts differ, the code returns before it builds anything.
