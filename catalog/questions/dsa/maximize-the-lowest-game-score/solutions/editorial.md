## Raise the target, and sweep once for every end

The player can wander in countless ways, and each move changes one score. It is hard to say which walk is best. So turn the question round: pick a target, and ask whether every cell can reach it.

A target tells us how often to land on each cell. Divide the target by the cell's points and round up. For target 3, a cell worth 2 needs two landings.

Now, how many moves does that take? Every walk that lands on every cell has the same shape. The picture below takes one apart, from the second example.

<figure data-figure="walk"></figure>

There is a **straight walk**: out to the last cell, then back to the cell where the walk ends. It lands once on each cell before the end, and twice on each cell from the end on. The last cell is the exception: the walk turns round there, so it gets only one. The rest is made of **bounces**. A bounce crosses one gap and comes back. It costs two moves and gives both cells beside the gap one landing.

So we want the fewest bounces. Go over the cells from the left. When a cell is short, everything before it is already settled, so a bounce to the left would waste its other landing. Bounce with the right neighbour instead. The last cell has only a left one.

We don't know where the best walk ends, so we try every end. Then we raise the target by one, until no end fits. The picture below shows every bounce added on the second example. Watch target 3: it fails when the walk ends at cell 2, and fits when it ends at cell 1.

<figure data-figure="sweep"></figure>

One sweep is O(n), and there are `n` ends for each target. That is O(n² × answer) time and O(n) space. With 50,000 cells and answers in the billions, both the targets and the ends must go faster.

## Test a target score, then check the moves in linear time

### Fewer targets

If a target can be reached, so can every lower one. So one check rules out a whole side. Check the middle target. If it fits, drop everything below it. If it doesn't, drop it and everything above. This is binary search on the answer.

<figure data-figure="halve"></figure>

### Counting bounces without the sweep

Pick some cells, no two of them neighbours. No bounce can help two of them, since a bounce only reaches a pair of neighbours. So their shortages add up, and no plan has fewer bounces than that sum. The picture below uses the fourth example.

<figure data-figure="apart"></figure>

The sweep always meets the heaviest such sum. After each cell, its total either stays the same or becomes the total from two cells back plus this cell's shortage. It is the larger of the two. That is exactly how the heaviest set with no two neighbours is built: skip this cell, or take it and skip the one before. Such a set is called an independent set.

### All the ends at once

Moving the end changes a cell's shortage only when the cell changes sides. So every end can share the same two passes. One pass from the right stores the best totals from each cell on. Another from the left carries the best total so far. Each is kept twice, with the cell at the split skipped and with it taken.

For each end, join a left total to a right one. Any pair will do except taken with taken, because those two cells are neighbours. In the picture below, a total of minus infinity marks a side with no cell to take.

<figure data-figure="ends"></figure>

Target 5 costs too many moves at the first three ends, and fits in exactly 14 at cell 3. That is why the walk can't be forced to end on the last cell. With points 4 and 9 and 7 moves, that mistake gives 12, but stopping on cell 0 gives 16.

### Cost

The lowest score can't beat the average, so targets stay below about `m × max(points) / n`. Halving that range takes O(log(m × max(points))) checks, and each check is a few passes over the row. That is O(n log(m × max(points))) time. The stored right totals take O(n) space. Targets and products pass 32 bits, so use 64-bit integers.
