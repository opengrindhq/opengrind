## Try every walk in letter order

We want the smallest letter at every step, but the walk must also be home when the steps run out. A small letter now can make that impossible later.

Suppose we always take the smallest letter whose cell is free. In the fourth example that gives D, L, L, R. The four steps are used up, and the walk is on cell (1, 1), which is row 1, column 1. The start is at (0, 2).

So when a walk fails, back up. Take back its last letter and try the next one. Letters are always tried in the order D, L, R, U, so whole walks are tried from smallest to largest. The first one that gets home is the answer.

The picture below runs this on the fourth example. Watch cell (1, 0), the bottom left corner. We only learn that it is a dead end after trying every way out of it.

<figure data-figure="every-walk"></figure>

This is called backtracking. It is correct, but each step has up to four choices, so it can take O(4^k) time. When no walk gets home, it tries them all. The space is O(k), for the letters and the calls in progress.

## Mark the cells that can get home, then walk

Backtracking keeps asking one question: from this cell, with this many steps left, can the walk still get home? The path that led to the cell doesn't matter. So we can answer the question once for every cell, before walking at all.

Start at the end. With 0 steps left, only the start is home. With 1 step left, a cell can get home if one move lands on the start. In general, a cell can get home with `left` steps if a free neighbor can get home with `left - 1`.

The picture below fills in one grid for each number of steps left. Each grid needs only the one before it.

<figure data-figure="home-cells"></figure>

This is dynamic programming: each grid is built from answers we already have. If the start isn't marked with `k` steps left, no closed walk exists, and we return an empty string.

Now walk. At each cell, take the first letter in D, L, R, U order that lands on a cell marked for the steps left after the move. Watch the third letter in the picture below. L lands on a free cell, and the first idea took it. Here L is refused at once, because its cell isn't marked.

<figure data-figure="marked-walk"></figure>

### Why it never gets stuck

A cell is marked only because some neighbor is marked with one step fewer. So from a marked cell there is always a next letter, down to 0 steps left, where the only marked cell is the start.

The string is also the smallest. Every smaller letter we skip leads off the grid, into an obstacle, or to a cell with no way home in time.

### The word "exactly"

A mark means exactly `left` steps, not at most `left`. Suppose we also kept a cell marked because it was marked with fewer steps left. On an open 3 by 3 grid with `k = 5`, the start would stay marked, but no closed walk has an odd number of steps. Every D needs a U, and every L needs an R.

### Cost

There are `k` grids of `N × M` cells after the first, and each cell looks at four neighbors. That is O(k × N × M) time, at most about 1.6 million looks here. Keeping every grid for the walk takes O(k × N × M) space.
