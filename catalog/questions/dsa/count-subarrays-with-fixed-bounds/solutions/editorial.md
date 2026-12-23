## Check every run

What's hard here: a run must avoid some values and must also hold two others. And a long list has billions of runs, so we can't look at each one. Looking at each one is still the place to start.

Fix a start. Move the end one value at a time, and keep the smallest value `low` and the largest value `high` so far. Each time they equal `min_k` and `max_k`, count one run. Then do the same from the next start.

The picture below runs this on the first example. The grid has a cell for every run: its row is the start, its column the end.

<figure data-figure="every-run"></figure>

No run is skipped, so the count is right. But a list of `n` values has about n²/2 runs. That is O(n²) time. For 100,000 values it is about 5 billion checks, which is too slow. We store a few numbers, so it is O(1) space.

Now look down a column of the grid instead of along a row. Every run in it has the same end.

## Track the last bad value and the last bounds in one scan

Call a value bad when it is below `min_k` or above `max_k`. For one end, `r`, how many starts work? Two rules decide it:

- **The run holds no bad value.** So it starts after the last bad value.
- **The run holds both bounds.** So it starts no later than the last `min_k`, and no later than the last `max_k`. The earlier of those two places decides.

The insight: the starts that work are one unbroken stretch, and three positions give both its ends. So we scan once and keep `bad`, `last_min` and `last_max`, each -1 until we see such a value. At each end:

1. Update the positions that the new value changes.
2. Take `earliest`, the smaller of `last_min` and `last_max`.
3. The starts from `bad + 1` to `earliest` work. That is `earliest - bad` of them, or none when this is negative. Add them.

In the picture below, each step settles a whole column. Watch the purple value, the earlier of the last 2 and the last 4. The green cells start just below the red ones and stop at its row.

<figure data-figure="last-positions"></figure>

The columns add 0, 0, 2, 2, 0, 0 and 1, which makes 5.

### Why nothing is missed

Every run has one end, so it sits in exactly one column. There it is counted when its start is after `bad` and at or before `earliest`. With such a start, every value is between the bounds and both bounds are inside, so they are its smallest and largest. With any other start, one of the two rules is broken.

### Two traps

- **Letting the count go negative.** On `[2, 4, 9, 2, 4]` with bounds 2 and 4, the 9 comes after both bounds, so `earliest - bad` is -2. Adding that takes away runs we already counted. The total ends at -1, but the answer is 2.
- **Checking only that values are in range.** On `[3, 3, 4]` with bounds 2 and 4, every value is in range, so this counts all 6 runs. But there is no 2, so the answer is 0.

### Cost

Each value costs a few comparisons and one subtraction. That is constant work, so the scan is O(n) time. We store three positions and a few numbers, so it is O(1) space.

The total can be large. A list of 100,000 equal values, with both bounds equal to that value, has 5,000,050,000 runs that count. That doesn't fit in 32 bits, so keep the total in a 64-bit integer.
