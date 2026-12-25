## Try every run

Flipping a run wins a head for every tails in it, and loses one for every heads. The best run may have to carry a few heads to reach more tails. So we can't tell at a glance where it starts or ends.

Give each coin a score: +1 for tails, -1 for heads. The scores of a run add up to its gain, its tails minus its heads. The answer is the heads we have now plus the largest gain.

The picture below stretches a run from coin 0 on `[1, 1, 0, 0, 1]`. Watch the gain change by one at each coin.

<figure data-figure="from-first"></figure>

No run from coin 0 helps here, so the start matters. The simplest way is to do the same from every start. The next picture takes one start at a time, and each row holds all its runs. It adds up scores the same way, and writes down only the best gain of the row.

<figure data-figure="every-start"></figure>

It is correct, because no run is skipped. But 100,000 coins have about 5 billion runs. That is O(n²) time and O(1) space, which is too slow.

## One pass with a running gain

The rows score the same coins again and again. Compare two runs that end at the same coin instead. The picture below does that on the first example.

<figure data-figure="front"></figure>

Both runs collect the same scores from there on. So **a front with a gain below zero only holds a run back**, and we can drop it for good.

That leaves one open run to keep as we walk. Add each coin's score to its `gain`. If the gain falls below zero, drop the run: `gain` goes back to 0 and a fresh run starts at the next coin. `best` remembers the largest gain so far.

The picture below walks the first example. Watch coin 2, where the open run is dropped.

<figure data-figure="walk"></figure>

This is Kadane's algorithm, run on the scores.

### Why nothing is missed

Every run ends at some coin, so it is enough to know the best gain ending at each one. Could a different start do better than the open run's?

- **An earlier start** carries a dropped front, or the last part of one. That part's gain is below zero too, since the coins before it never summed below zero. Without it the run does better.
- **A later start** leaves out the first coins of the open run. Their gain was never below zero, or we would have dropped them. So leaving them out can't help.

### Flipping nothing

`best` starts at 0, because we may flip nothing. On `[1]` the only flip loses the head, so the answer stays 1. Suppose you start `best` at the first coin's score, and compare it with the gain before you set that back to 0. Then you force a flip, and `[1]` returns 0.

When every coin is tails, the run is never dropped. So the whole row is tried, and the answer is its length.

### Shortcuts that fail

Flipping the whole row on `[1, 1, 1, 1, 0, 0, 1, 1]` leaves 2 heads, but flipping only the two tails gives 8. Flipping a single coin on `[0, 0, 1, 0, 0, 0, 1, 0]` gives 3 heads, but the whole row gives 6.

### Cost

Each coin takes a few steps of work, so this is O(n) time. We keep only `heads`, `gain` and `best`, so it is O(1) space.
