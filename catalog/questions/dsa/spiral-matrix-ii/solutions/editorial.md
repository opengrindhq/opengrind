## Turn when blocked

Counting from 1 to `n × n` is easy. The hard part is knowing where to turn, because each lap of the spiral turns sooner than the one before.

The statement already gives a rule for that. Start with a grid of zeros, where 0 means empty. Stand on the top left cell, facing right. Write the next number, then look one cell ahead. If that cell is off the grid or already filled, turn clockwise. Then step forward.

The picture below runs this on a 3 by 3 grid. Watch the step that writes 8. The cell above it is on the grid, but it holds 1 already, so the walk turns there.

<figure data-figure="turn-rule"></figure>

### The trap

The first three turns all happen at the edge of the grid, so checking only for the edge looks like enough. It isn't. On the test `filled-start-trap`, the same 3 by 3 grid, that code goes up past 8 and writes 9 over the 1. The centre stays 0.

### Cost

There are `n × n` numbers, and each one takes constant work, so the time is O(n²). The grid takes O(n²) space, which any answer needs. Beyond that, the walk keeps only its position and direction.

No answer can be faster, since every cell has to be written. But this walk makes a decision at every cell, and it reads the grid to steer. We can work out the turns instead.

## Fill one side at a time

At the start, the empty part is the whole grid. The spiral first fills its top row. Take that row away, and what is empty is still a rectangle. The next side, the right column, is one full edge of that rectangle, and so is every side after it.

So four numbers always describe what is empty: its first and last row, `top` and `bottom`, and its first and last column, `left` and `right`. We call them the limits. Each lap fills four sides, and moves one limit in as soon as its side is full:

1. the top row, left to right, then `top` goes down by one;
2. the right column, top to bottom, then `right` goes left by one;
3. the bottom row, right to left, then `bottom` goes up by one;
4. the left column, bottom to top, then `left` goes right by one.

Laps go on while `top ≤ bottom` and `left ≤ right`, which means some cell is still empty. This is often called layer-by-layer traversal.

The picture below runs it on a 5 by 5 grid, one side per step. Watch the empty part shrink from the edges until only the centre is left.

<figure data-figure="four-limits"></figure>

### Why it is correct

Each side starts beside the cell where the last one ended, so the numbers follow the spiral. A side is filled only between the limits, and its own limit then moves past it. So no later side can touch it, and no corner is written twice. The loop ends only when nothing is empty, so no cell is missed.

The code checks the limits again before the bottom row and the left column. On a square those checks never change the answer, because rows and columns run out together. They matter for a grid with more columns than rows, or more rows than columns.

### The trap

It is tempting to count the rings first, as half of `n`. That works when `n` is even. When `n` is odd, one cell is left inside the last full ring. The picture below runs that code on the test `odd-centre-trap`, and the centre stays 0. Looping while `top < bottom` makes the same mistake.

<figure data-figure="missed-centre"></figure>

### Cost

Each cell is written once, so the time is O(n²). The grid takes O(n²) space. Beyond the grid, the code keeps only the four limits and the next number.
