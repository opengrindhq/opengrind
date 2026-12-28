## Score every subarray

A run's score depends on two things at once: its sum and its length. We have to count the runs that stay below `k`, and a list of n values has about n²/2 runs.

The plain way scores them all. Fix a start and take in one value at a time on the right. Add each new value to a running sum, multiply by the length, and count the run if the score is below `k`.

The picture below does this on the first example. The grid has a cell for every run: its row is the start, its column the end. Each step writes one score.

<figure data-figure="every-run"></figure>

No run is skipped, so the count is right. But 100,000 values make about 5 billion runs. The time is O(n²). We keep a sum and a count, so the space is O(1).

Look at the full grid once more. Along a row, the runs get longer and the scores only grow. Down a column, the runs get shorter and the scores only shrink.

We could stop a row at its first score that is too big. That doesn't help when `k` is large: 100,000 ones score only 10 billion in all, so no row would ever stop. We need to skip the small scores too.

## Slide a window that stays under k

Every value is at least 1. So a longer run has a bigger sum and a bigger length, and its score must be higher. That one fact lets us skip cells in two ways.

A score that is too big finishes its row. Every longer run from that start scores even more, so none of them count.

A score below `k` settles the cells under it. Those runs end at the same box but start later, so they score even less. They all count.

So keep one run, from `left` to `right`, with its sum. This run is called a window. Take in one box on the right. While the score is `k` or more, take the value at `left` out of the sum and move `left` one place right.

When the score is below `k`, every start from `left` to `right` counts. That adds the window's length, `right - left + 1`.

The picture below runs this on the fourth example. Watch the grid: a red cell crosses out the rest of its row, and a green one brings in the cells under it. Those cells stay empty, because nobody had to score them.

<figure data-figure="window"></figure>

The grid has 21 runs, and only ten were scored. This technique is called a sliding window.

### Why nothing is missed

`left` passes a start only when the run from there to `right` scores `k` or more. Taking in more boxes can only raise that score. So the start is finished for every later `right` too, and `left` never goes back.

Every run ends at exactly one box. We count it when `right` is there, so it is counted once.

### The traps

**Counting a score equal to `k`.** The limit is strict, so the loop must drop a box while the score is at least `k`, not only while it is above. Take the values 2 and 3 with `k = 10`. The pair scores exactly 10, so the answer is 2. Shrinking only above `k` gives 3.

**Adding one for each `right`.** A window of three boxes holds three runs that end at `right`. On the first example, adding one each time gives 3, but the answer is 4.

**Using a 32-bit sum.** With 100,000 values of 100,000, the sum reaches 10 billion and the score reaches 10^15. Keep the sum, the score and the total in 64-bit integers.

### Cost

There is a loop inside a loop, but `left` only moves forward. Each box enters the window once and leaves at most once. That is at most `2n` moves, so the time is O(n). We store two positions, a sum, a length, a score and a count, so the space is O(1).
