## Walk the spiral leg by leg

The walk leaves the grid and comes back. That makes it hard to say which cell comes next from the grid's edges alone.

So don't use the edges to steer. Follow the walk itself, step by step, and use the grid for one thing only: deciding whether to keep the cell you are on. Following a process exactly as described is called simulation.

### When to turn

The walk always turns right, so the directions repeat: east, south, west, north. What we need is the length of each leg, the walk between two turns.

A leg has to end just past the cells already walked. If it ended sooner, the next leg would walk over them. So its length is the number of columns they span, for a leg east or west, or the number of rows, for a leg north or south.

Each leg east or west adds one column to that span. Each leg north or south adds one row. The two take turns, so the lengths come in pairs: 1, 1, 2, 2, 3, 3, and so on.

The picture below walks the second example one leg at a time. Before each step, count the columns or rows the blue cells span: that is the length of the next leg.

<figure data-figure="legs"></figure>

In code, `leg` starts at 1. An inner loop walks two legs of that length, turning after each, and then `leg` grows by 1.

### What to keep

A step outside the grid still counts as a step of its leg. It just adds nothing to the answer. The picture below takes the same walk one cell at a time. Watch the five steps outside, and the step that comes back in.

<figure data-figure="walk"></figure>

The start is kept before the first step. After that, each step checks that `row` and `col` are both in range. The walk stops as soon as the answer holds `rows × cols` cells.

### Why it's correct

Each leg runs right along the side of the cells already walked, so the spiral grows with no gaps. In the end it covers any grid around the start. It never steps on a cell twice, so when `rows × cols` cells are kept, they are all the cells of the grid.

Two slips are common. Stopping at the first step outside loses every cell reached after coming back. With one row of four cells and a start at `[0, 1]`, that returns two cells instead of four. The other slip is making every leg longer than the last: 1, 2, 3, 4. From the top-left corner of a 3 × 3 grid, the second leg then goes two steps south, and the walk skips `[1, 0]` for good.

### Cost

Let `m` be the larger of `rows` and `cols`. The worst start is at an edge, with the farthest cells on the other side. The spiral then has to reach about `m` cells in every direction, a square with sides of about `2m`. That is about 4m² steps, so the time is O(max(rows, cols)²).

For a single row of 100 cells, started at the right end, the walk takes 39,303 steps to keep 100 cells. For 100 × 100, no start takes more than 40,000, which is still fast.

The answer holds `rows × cols` cells, so the space is O(rows × cols). Besides the answer, we store only a few numbers.
