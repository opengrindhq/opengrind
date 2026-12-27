## Rotate and score every start

Each rotation moves every entry to a new position. So an entry that scores now may lose its point after the next rotation, and another may gain one.

The direct way is to try them all. For each `k`, build the rotated array and count the values that are at most their position. Keep the first rotation with the highest score.

The picture below runs this on the second example, `nums = [0, 4, 4, 1, 2]`. Watch the green entries change from one rotation to the next.

<figure data-figure="score-each-rotation"></figure>

It is correct, because no rotation is skipped. But each rotation is a full pass over the array. With 100,000 entries and 100,000 rotations, that is 10 billion comparisons. The time is O(n²), and the rotated array takes O(n) space.

## Mark the rotations that block each entry

Don't ask which entries score in one rotation. Take one entry, and ask which rotations cost it its point. We say those rotations block the entry.

One more rotation moves an entry one position earlier. From position 0 it wraps round to position `n - 1`. An entry with value `v` is too early at positions 0 to `v - 1`. So exactly `v` rotations block it, and they come one after another.

We also know where they end. The entry at index `i` reaches position 0 at rotation `i`. So its blocked rotations are the `v` rotations that end at `i`.

The picture below shows where each entry lands. Watch the rows of the two 4s: their runs go past the last rotation and continue from rotation 0.

<figure data-figure="blocked-runs"></figure>

A rotation scores best when it blocks the fewest entries. So we need the number of blue cells in each column. Shading every cell would be O(n²) again, because one run can be almost `n` long.

Record only the changes instead. A run adds 1 to the count where it starts, and takes 1 off just after it ends. A run that wraps is two pieces, and each piece gets its own two marks.

<figure data-figure="mark-the-runs"></figure>

Now walk the rotations from 0 and keep a running total of the marks. The total at `k` is the number of entries that rotation `k` blocks.

<figure data-figure="add-up"></figure>

The totals are 2, 2, 1, 3 and 3. Rotation 2 blocks one entry of the five, so it scores 4 points. A list of changes like `marks` is called a difference array.

### Why the total is right

Take one piece of a run. Before it starts, it has added nothing to the total. Inside it, it has added 1. After it ends, the 1 is taken off again. So the total counts exactly the runs that cover rotation `k`.

The walk goes from the smallest rotation up, and only a smaller total replaces the best. So a tie keeps the smaller rotation.

### The runs that wrap

It is easy to mark only the runs that fit between rotation 0 and the last one. The picture below does that on `nums = [3, 3, 0, 1]`. Both 3s have runs that wrap, so they are never marked.

<figure data-figure="wrap-dropped"></figure>

Rotation 0 seems to block nothing, so it wins. In fact it blocks both 3s, and the answer is rotation 1.

### Cost

Each entry writes at most four marks, however long its run is. The walk then reads one mark for each rotation. That is O(n) time. The marks take `n + 1` boxes, so the space is O(n).
