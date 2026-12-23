## Try every run

The values can be negative. So a sum can pass `k`, fall back, and reach `k` again further on. We can't stop at the first match.

The simplest way is to try every run. Fix a start, then take in one value at a time. Each time the sum is `k`, compare the run's length with the best so far.

The picture below runs this on the fourth example, `nums = [-2, 7, -7, 5]` with `k = 5`. The grid beside the list has a cell for every run: the row is its start, the column its end. Each step fills one cell, and a sum of 5 turns green.

<figure data-figure="every-run"></figure>

It is correct, because no run is skipped. But 200,000 values make about 20 billion runs. That is O(n²) time and O(1) space, which is too slow. We need a way to settle many runs at once.

## Running totals with first positions

Keep one running total from the front of the list. In `[-2, 7, -7, 5]` it goes -2, 5, -2, 3.

Look at the run `7, -7, 5`. The total at its end is 3. The total just before it was -2. The run is what was added in between: 3 − (−2) = 5.

So a run sums to `k` exactly when the total before it was the current total minus `k`. If that total came up several times, we want the first. The earlier a run starts, the longer it is.

Keep a table from each running total to the first position where it came up. It starts with total 0 at position -1, for runs that start at the front. For each value:

1. Add it to the running total.
2. Work out the total needed: the running total minus `k`.
3. If the table has that total, the run's length is this position minus the stored one. Keep the longest.
4. Store the running total with this position, unless the table already has it.

The picture below runs this on the same list. Each row of the grid is now labelled with the total before its runs. Watch the last step: two runs in the column sum to 5, and the table points at the longer one.

<figure data-figure="first-totals"></figure>

A running total like this is called a prefix sum. The table is a hash map.

### Why nothing is missed

Every run has one end, and one total just before its start. When we reach that end, the total is already in the table. If it came up more than once, the table has its first position, which gives the longest run with this end. The best over all ends is the answer.

Storing the latest position instead is the common slip. On `nums = [0, 2, -2, 2]` with `k = 2` it returns 1, but the answer is 4.

### Why not a sliding window

A sliding window grows to the right and drops values from the left while its sum is too big. That works when no value is negative. The picture below shows it on our list.

<figure data-figure="window"></figure>

The window tries one start for each end. Once values can be negative, the sum no longer says which way to move the start.

### Cost

Each value costs one lookup and at most one new entry, which take constant time on average. So this is O(n) time. The table can hold up to `n + 1` different totals, so it is O(n) space.
