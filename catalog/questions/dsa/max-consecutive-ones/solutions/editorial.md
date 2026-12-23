## Scan from every start

Counting the 1s is easy. But only 1s that touch count together, and we don't know where the longest run starts.

So try every start. From each position, walk right and count the 1s. Stop at a 0 or at the end of the list. Keep the largest count.

The picture below does this on `[1, 1, 0, 1, 1, 1]`. The grid has a row for each start and a column for each box. Look down the last column: three different walks read the same box.

<figure data-figure="every-start"></figure>

It is correct, because the longest run has a first 1, and we try every start. But a long run is counted again from each of its boxes. On a list of 100,000 ones that is about 5 billion reads. The time is O(n²) and the space is O(1).

## Count the current run

A walk that starts in the middle of a run counts only the end of that run. The walk from the run's first 1 is always longer, so the others can be skipped.

That means we never go back. If the run ending at the box before had length 4 and this box is a 1, the run ending here has length 5. If this box is a 0, the count goes back to 0.

So two numbers are enough. `run` is the length of the run that ends at the box just read. `best` is the largest `run` so far. This is called a single pass, or a linear scan.

The picture below reads the same list. Watch the `run` row: each number comes from the one before it. In the grid, every column is now read once, and the skipped walks are crossed out.

<figure data-figure="one-pass"></figure>

### Why nothing is missed

Every run ends at some box. When we read that box, `run` holds the whole length of the run, and we compare it with `best` right then. So the longest run is always compared.

A 0 resets `run`, never `best`. The longest run may be far behind us, and `best` is the only record of it.

### The traps

**Comparing only when a 0 ends the run.** A run that reaches the end of the list never meets a 0. The picture below shows this version return 2 when the answer is 3.

<figure data-figure="late-record"></figure>

Raising `best` at every 1 avoids this, with no extra check after the loop.

**Adding up all the 1s.** On `[1, 1, 0, 1, 1, 1, 0]` that gives 5. The 0 in the middle splits them, so the answer is 3.

### Cost

Each number is read once, with constant work, so the time is O(n). Only `run` and `best` are kept, so the space is O(1).
