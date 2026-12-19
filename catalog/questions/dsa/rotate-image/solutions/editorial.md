## Swap across the diagonal, then mirror each row

Almost every value must move, but the grid has no spare room. Write a value into its new cell and you wipe out the value that was there.

With a second grid it is easy. The value at row `r`, column `c` goes to row `c`, column `n - 1 - r`. Copy each value into a fresh grid, then copy it back. That takes O(n²) time but also O(n²) extra space, and the statement rules the second grid out.

A quarter turn splits into two moves that each work in place, because each only swaps pairs of cells. First, swap the cell at row `r`, column `c` with the cell at row `c`, column `r`. This mirrors the grid across its diagonal, so each column becomes a row. It is called transposing. Second, reverse each row.

Why is that a quarter turn? After the swaps, row `r` holds column `r`, read top to bottom. The turned grid wants column `r` read bottom to top. Reversing the row fixes the order.

The picture below runs it on the second example. Watch the goal on the right: each row turns green as soon as the reversed row matches it.

<figure data-figure="mirror"></figure>

Only cells above the diagonal start a swap, since `col` starts at `row + 1`. If the inner loop ran over every column, each pair would swap twice and end where it began.

Each pair is swapped once and each row reversed once, so the time is O(n²). A swap holds one value at a time, so the extra space is O(1).

## Turn each ring of four cells

The two flips move most values twice. To move each value once, look at where a single value travels.

Follow the top-left corner of a 5 by 5 grid. It goes to the top-right, then the bottom-right, then the bottom-left, then back to the start. Four cells trade places in a closed loop, and no other cell joins in. Every cell is in exactly one such loop of four. The one exception is the centre of an odd grid, which a turn leaves in place.

So turn one loop at a time. Save the top value. Pull the left value up into the top cell, the bottom value into the left, and the right value into the bottom. Then drop the saved value into the right. One saved value is enough, because every other cell is overwritten only after its value has moved on.

The loops sit in rings. On the outer ring, a loop starts at each cell of the top side except the last, because that cell is the next side's corner. Once the outer ring is done, the ring inside it is the same problem on a smaller grid. Each ring is often called a layer.

The picture below runs this on the fourth example. The goal sits under the grid. Watch the green spread: each loop's four cells reach their final values at once, and nothing turned is touched again. A note marks where each saved value lands.

<figure data-figure="rings"></figure>

### The trap

A tempting shortcut turns only the loops that start in the top-left quarter of the grid. On an even grid that covers every cell. On an odd grid the middle row and the middle column are in no quarter, so they never move. The picture below runs the shortcut on the same grid. The test `odd-middle` catches it on a 3 by 3 grid.

<figure data-figure="quarters"></figure>

The ring walk has no such gap. In each ring a loop starts at every cell of the top side but the last, so the middle of each side is turned too.

### Cost

Each cell other than the centre is written exactly once, so the time is O(n²), with about half the writes of the two flips. The extra space is the one saved value, so it is O(1).
