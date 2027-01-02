## Try both choices at every rest

Skipping a rest moves the start of every later road. That changes how long each later rest takes. So we can't judge a rest on its own.

First, avoid fractions. Count time in ticks, where one tick is the time to drive one kilometre. A road of `d` kilometres takes `d` ticks. An hour is `speed` ticks, and the deadline is `hours_before × speed` ticks. Every clock reading is now an integer.

The simplest way is to try both choices after every road. Rest until the next whole hour, or leave now and count one skip. Then solve the remaining roads the same way, and keep the smaller count.

Step through the picture, which runs the first example. Each box is the clock as a road starts. A red box leads to a late arrival. Watch the two orange boxes: both start the second road at 2.

<figure data-figure="tries"></figure>

No trip is missed, so this is correct. But `n` roads have `n - 1` rests, which makes `2^(n - 1)` trips. That is O(2^n) time, and O(n) space for the calls. It can't finish 1,000 roads.

## Table of the earliest clock for each number of skips

Take two trips that have driven the same roads and skipped the same number of rests. One clock says 5, the other says 4. The same roads remain for both. Leaving earlier never makes you arrive later, so the trip at 5 can be forgotten.

So we need only one number for each count of skips: the earliest clock. Call it `best[j]` for `j` skips. Each road turns the old row into a new one. From `best[j]`, drive the road, then do both:

- Rest: round up to a whole hour, and stay at `j` skips.
- Skip: keep the clock as it is, and move to `j + 1` skips.

When two trips land in the same box, the earlier clock stays. This is dynamic programming: each row is built only from the row before it.

Step through the picture, which runs the third example. Blue is the box being driven from. Orange is the rest, and purple is the skip. Watch the second road, where 4 replaces 5.

<figure data-figure="clocks"></figure>

After the last road, the answer is the first box that meets the deadline. If none does, return -1. The last road has no rest, so its arrival is never rounded up. The code still offers it to the next box, which is harmless: an earlier box already holds that arrival.

### Where near-misses break

Skipping rests from the front fails, because some rests are free. In `trap-early-skip` the first road ends on a whole hour, so skipping its rest gains nothing. That mistake returns 2, and the answer is 1.

Decimals fail too. With `dist = [6, 7, 5]`, `speed = 3` and 6 hours, skipping one rest arrives at exactly 6. Added up as decimals, the clock can land a hair past 6, and the code returns -1. Ticks give 1.

### Cost

There are `n` roads, and each visits at most `n` boxes with constant work. So this is O(n²) time. For 1,000 roads that is about half a million steps. Only two rows are kept, so it is O(n) space.
