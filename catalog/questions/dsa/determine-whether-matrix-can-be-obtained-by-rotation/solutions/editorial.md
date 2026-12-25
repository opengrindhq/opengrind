## Compare, turn, repeat

You may turn `mat` as many times as you like, so there seems to be no point at which it is safe to answer `false`.

Start with the plain idea. Compare `mat` with `target`. If they differ, turn it once and compare again. A match gives `true`. Each round reads all `n × n` cells. The trouble is a target that never matches: this would go on turning forever. We need two things, a rule for one turn and a reason to stop.

### One turn

Follow the corners. A clockwise turn lifts the bottom-left corner to the top-left, and sends the top-left corner to the top-right. So the left column, read from the bottom up, becomes the top row. Every other column works the same way: row `i` of the turned grid is column `i` of the old one, read from the bottom up.

In code, the turned grid's cell at row `i`, column `j` takes the old value at row `n - 1 - j`, column `i`. The picture below makes one turn on the first example. Watch the blue cell start at the bottom of each column and climb.

<figure data-figure="turn-rule"></figure>

### When to stop

Four quarter turns make a full circle, so every cell is back where it began. After that, turning only repeats grids we have already compared. So there are at most four different grids: `mat` itself, and the results of one, two and three turns.

That is why the code never misses a match. Any number of turns gives one of those four grids, and each is compared with `target` before the loop ends.

The picture below shows a target that no turn makes. Each grid has a red cell, and the last turn brings `mat` back.

<figure data-figure="reach"></figure>

The code's fourth turn is never compared, because it would only give `mat` again. Leaving it in keeps the loop simple.

### The traps

The easiest slip is to read each column from the top down. That swaps rows and columns, which is called transposing. It makes a mirror image, not a turn. The picture below shows it returning `true` on the test `reflection-not-rotation`, where the answer is `false`.

<figure data-figure="mirror"></figure>

The other slips leave out some of the four grids:

- Turning before the first comparison, and only three times, never compares `mat` itself. The test `trap-no-turn` catches it.
- Stopping after one turn misses a match that needs two. The test `trap-half-turn` catches it.

Some grids look the same after a turn, such as one filled with 0s. Then the code compares the same grid more than once, which does no harm.

### Cost

A grid has `n × n` cells. Each comparison and each turn visits every cell at most once, and there are at most four of each. So the time is O(n²). Each turn builds another grid, so the extra space is O(n²) too.

No method can always skip cells, because a single cell can decide the answer. Only the space could shrink, by turning the grid in place or by comparing cells without building the turned grid. With `n` at most 10, neither is worth the extra care.
