## Measure a run from every start

A run ends at the first value that fails to rise. That part is easy to see. What we don't know is where the longest run begins.

So try every start. From each position, walk right while each value is greater than the one just before it. Keep the length of the longest walk.

The picture below does this on `[20, 50, 30, 30, 40, 60, 10]`. The grid has a row for each start and a column for each position. Look at the last rise: three walks in a row read the 60.

<figure data-figure="every-start"></figure>

It is correct, because the longest run has a first value, and we try them all. But a long rise is measured again from each of its values. If all 10,000 values rise, that is about 50 million comparisons. The time is O(n²) and the space is O(1).

## Keep a running count

A walk that starts in the middle of a run misses the run's first value. So it is always shorter than the walk that starts there, and we can skip it.

Whether a value joins the run depends only on the value just before it. Say the run ending at the previous value has length 4. If this value is greater, the run ending here has length 5. If not, a new run starts here, with length 1.

So two numbers are enough. `run` is the length of the run that ends at the value just read. `best` is the largest `run` so far. Reading the list once like this is called a single pass, or a linear scan.

The picture below reads the same list. Watch the `run` row: each number comes from the one before it. In the grid, the skipped walks are crossed out.

<figure data-figure="one-pass"></figure>

### Why nothing is missed

Every run ends at some value. When we read that value, `run` holds the whole length, and we compare it with `best` right then. So the longest run is always compared, even when it reaches the end of the list.

A break resets `run`, never `best`. The longest run may be far behind us, and `best` is the only record of it.

### The traps

**Comparing with the first value of the run.** Each value must beat the one just before it, not only the first. The picture below shows this mistake return 6 when the answer is 3.

<figure data-figure="wrong-compare"></figure>

**Letting equal values count.** On `[4, 4, 4, 4]`, testing with `>=` returns 4. No value rises, so the answer is 1.

**Resetting to 0.** The value that breaks a run is the first value of the next one. So the count goes back to 1.

### Cost

Each value is compared once with the one before it, so the time is O(n). Only a few numbers are kept, so the space is O(1).
