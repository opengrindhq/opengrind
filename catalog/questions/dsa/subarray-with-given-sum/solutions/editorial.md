## Try every run

The values can be negative. So a run's sum can pass the target, fall back, and hit it further on. A sum that is too big tells us nothing about the longer runs.

The simplest way is to try every run. Fix a start, then take in one value at a time. When the sum is the target, return the start and the end.

The picture below runs this on the third example, `nums = [3, -3, 9, -1]` with `target = 5`. The grid beside the list has a cell for every run: the row is its start, the column its end. Each step fills one cell.

<figure data-figure="every-run"></figure>

It is correct, because it skips no run until one works. But 100,000 values make about 5 billion runs. That is O(n²) time and O(1) space, which is too slow. We need a way to settle many runs at once.

## Running totals and a map of first positions

Keep one running total from the front of the list. In `[3, -3, 9, -1]` it goes 3, 0, 9, 8.

Look at the run `-3, 9, -1`. The total at its end is 8. The total just before it was 3. The run is what was added in between: 8 − 3 = 5.

So a run adds up to the target exactly when the total before it was the current total minus the target. For each end we need one fact: did that total come up earlier, and where?

Keep a table from each running total to the position where a run right after it starts. It begins with total 0 at position 0, for runs that start at the front. For each value:

1. Add it to the running total.
2. Work out the total needed: the running total minus the target.
3. If the table has it, return the position stored there and this one.
4. If not, store the running total with the next position, unless the table already has it.

The picture below runs this on the same list. Each row of the grid is now labelled with the total before its runs. Watch the table: the answer appears the moment 8 finds the 3 it needs.

<figure data-figure="running-totals"></figure>

A running total like this is called a prefix sum. The table is a hash map.

### Why nothing is missed

Every run has one end, and one total just before its start. When we reach that end, the total is already in the table. So if some run ending there works, the lookup finds one. If every lookup misses, no run works, and the answer is `[-1, -1]`.

Look up before storing. With a target of 0, the total needed is the current total itself. If it is already stored, the lookup finds an empty run. On `nums = [1, 2]` with `target = 0`, that mistake returns `[1, 0]`, but the answer is `[-1, -1]`.

### Why not a sliding window

A sliding window grows to the right, and drops values from the left while its sum is too big. That works when no value is negative. The picture below shows it on our list.

<figure data-figure="window"></figure>

The window drops its start as soon as the sum passes the target. Once values can be negative, a later value could still have saved that start.

### Cost

Each value costs one lookup and at most one new entry, which take constant time on average. So this is O(n) time. The table can hold up to `n + 1` different totals, so it is O(n) space.
