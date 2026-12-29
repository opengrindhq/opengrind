## Number every cell

Each move is easy to follow with a finger. The answer isn't a direction, though: it is a cell number, and a right move and a down move change that number by different amounts.

The simplest way is to do what you would do on paper. Write out the whole grid with its numbers. Then follow the moves through it, and read the number in the cell where the snake stops.

The picture below does this on the first example. Watch the first four steps: each row starts where the last one ended.

<figure data-figure="number-grid"></figure>

It is correct, because the numbers are written exactly as the question numbers them. But it writes `n × n` numbers and reads one. With `m` moves, that is O(n² + m) time and O(n²) space.

On a grid of at most 100 cells, that is fast enough. Still, we can do without the grid.

## Track the row and column

What does a cell's number tell you? The cells are numbered in order from 0, so it is the count of cells that come before it.

Those cells are easy to count. Every row above is full, with `n` cells each. In the snake's own row, only the cells to its left come before it. The picture below counts them for the cell where the first example stops.

<figure data-figure="count-before"></figure>

So the number is `row * n + col`, and the row and column are all we need. Start both at 0. Each move changes one of them by one:

- `"UP"` takes one from the row, and `"DOWN"` adds one.
- `"LEFT"` takes one from the column, and `"RIGHT"` adds one.

Following the moves one by one like this is called simulation. The picture below runs it on the fourth example, which uses all four directions. Watch the card: one number changes at each step. The cell number is worked out once, after the last move.

<figure data-figure="two-numbers"></figure>

### Why it is correct

The row and column start on the snake's cell. Each move changes them exactly as it moves the snake, so they still match after every move. No move leaves the grid, so there are no edges to check.

The trap is in the last line. Written as `col * n + row`, it counts full columns instead of full rows. On `n = 10` with three moves right and one down, that returns 31, but the answer is 13. The mistake hides whenever the snake stops with its row equal to its column, as in the second and third examples.

### The same idea with one number

You can also keep only the cell number. A move right adds 1, a move left takes 1 away, a move down adds `n`, and a move up takes `n` away. This works because one row down is exactly `n` cells later. It costs the same, so use whichever you find easier to get right.

### Cost

Each of the `m` moves takes constant work, so this is O(m) time. Only two numbers are kept, so it is O(1) space, however large the grid is.
