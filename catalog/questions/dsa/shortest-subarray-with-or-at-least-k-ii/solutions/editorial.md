## Walk right from every start

You can see at once whether a run is good, but not where the shortest one starts.

So try every start. Walk right from it, OR-ing values in, and stop at the first good run. OR never loses a one as the run grows, so every longer run from this start is good too, but longer. Keep the shortest run found.

The picture below does this on `nums = [4, 2, 1, 1]` with `k = 5`. The grid has a cell for every run: its row is the start, its column the end. Each step settles one row.

<figure data-figure="every-run"></figure>

It is correct, because every start gets its shortest good run. But each walk goes over the same values again. When no run is good, 200,000 values make about 20 billion steps. That is O(n²) time and O(1) space.

## Keep one run and move both its ends

The insight: when a run is good, its start is finished. So drop the first value and keep the rest, with no new walk.

Call the run we keep the window. Take in one value on the right. While the window is good, measure it and drop its left value. When it is no longer good, take in the next value.

Dropping is the hard part, because OR has no undo. If the window's OR has a one and we drop a value with that one, does it stay? It stays only if another value in the window has it too. So count, for each binary column, how many values in the window have a one there. The OR has a one exactly where the count is above zero.

In the picture below, watch the count row when the 4 is dropped.

<figure data-figure="counts"></figure>

This is a sliding window with bit counts. The next picture runs the same code on the grid of runs. Now each step settles a whole column: every run with the same end.

<figure data-figure="window"></figure>

### Why nothing is missed

- **Dropping the left value.** The window was good, and we measured it. The same start with a later end is only longer.
- **Taking in the next value.** The window is not good. A later start with the same end has only some of its values, so its OR is no higher.

So neither end ever moves back, and every run is measured or ruled out.

### The traps

The first is to keep a single OR and take nothing out. The picture below does that on `[1, 2, 1]` with `k = 3`.

<figure data-figure="stale"></figure>

The second goes too far the other way: it clears every one of the dropped value. On `[3, 5, 12, 6, 1, 9, 2]` with `k = 13`, dropping the 3 would also clear a one that the 5 still has. The good run `[5, 12]` is never seen, and the code returns 3 instead of 2.

The third is to add instead of OR. On `[1, 1]` with `k = 2`, the sum reaches 2, but 1 OR 1 is still 1. The answer is `-1`.

If `k` is 0, every single value is good, so the window becomes empty after each drop. The check `left <= right` stops the loop there.

### Cost

Each value is taken in once and dropped at most once. Each time, the code goes over 31 counts, enough for any value up to 10⁹. That number doesn't grow with the list, so the time is O(n). The counts are all we store, so the space is O(1).
