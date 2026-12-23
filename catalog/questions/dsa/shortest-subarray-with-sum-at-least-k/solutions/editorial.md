## Check every subarray

The numbers can be negative. So a run's total can rise, fall, and rise again as the run grows. A run that is under `k` now may still reach it later.

The simplest way is to try every start. Add up the numbers to its right, and note the length the first time the total reaches `k`. Longer runs from that start can't beat it.

The picture below does this on the fourth example, `nums = [3, -2, 4, -3, 2, 3]` with `k = 5`. The grid has a cell for every run: the row is its start, the column its end. Each step settles one row.

<figure data-figure="every-start"></figure>

It is correct, because it finds the shortest run from every start. But 100,000 numbers make about 5 billion runs. That is O(n²) time and O(1) space, which is too slow.

## Running totals with a queue of candidate starts

When no number is negative, a sliding window solves this. It grows to the right, and drops numbers from the left while its total is `k` or more. The picture below tries that on our list.

<figure data-figure="window"></figure>

A negative number breaks it. Dropping numbers from the left can raise the total, and the window never finds out. We need another way to compare starts.

### Turn a run into two totals

Keep the total of all numbers so far, at every position. The picture below builds these totals. Its last step reads a run's total from just two of them.

<figure data-figure="running-totals"></figure>

A running total like this is called a prefix sum. A run's total is the one at its end minus the one before its start. So for each end, we look for an earlier total that is at most the current total minus `k`. The latest such start gives the shortest run.

### Forget the starts that can't win

Two kinds of start are never needed again.

- **Beaten.** An earlier total that is not smaller than the new one. The new start is closer to every later end, and its runs add up to at least as much.
- **Finished.** A start whose run has just reached `k`. Any later end makes a longer run from it.

The starts that remain have rising totals, so the smallest is always at the front. Keep them in a queue that is open at both ends. Finished starts leave from the front, and beaten ones from the back. This is called a monotonic deque.

Watch the last two steps below. One end finishes two starts, and the second run is the shorter one.

<figure data-figure="queue"></figure>

### Why nothing is missed

A start leaves only when a later one is at least as good, or when its own shortest run is measured. If the front total is too big, every other waiting total is bigger still. So one look at the front settles all of them.

Keep checking the front until it fails. Looking just once per end stops after the first of those two runs, and returns 3 here instead of 2.

It is also not enough to remember only the smallest total. On `nums = [4, -1, 3, 2]` with `k = 5`, that finds a run of 3. The closer start with total 3 gives the answer, 2.

### Cost

Each start joins the queue once and leaves at most once. So all the steps together take O(n) time. The totals and the queue hold up to `n + 1` entries each, so it is O(n) space. A total can reach 10 billion, so use 64-bit integers where the language has fixed sizes.
