## Check every hit on each query

The answer changes even when no new hit arrives. As time passes, old hits stop counting. So one running total is not enough: we also need to know when each hit came.

The simplest way is to store every timestamp. For a query at second `q`, work out the cutoff, `q - 300`. Then go through all the stored hits and count those after the cutoff.

The picture below runs the fourth example, one call per step. Watch the grey hits in the row of stored hits: they are too old, and the query checks them anyway.

<figure data-figure="recount"></figure>

Every answer is right. But nothing is ever thrown away, so each query checks every hit since the start.

A query takes O(h) time, where `h` is the number of hits recorded so far, and `hit` takes O(1). The space is O(h). With at most 300 calls that is fast enough. On a busy site that runs for months, it is not.

## Keep the hits in order and drop the old ones

Queries never go back in time, so the cutoff never moves back. A hit that is too old now is too old for every later query. We can drop it for good.

The old hits are also easy to find. Hits arrive in time order, so the oldest one we keep is always at the front.

So a query looks only at the front. While the front hit is at or before the cutoff, drop it. When the front is after the cutoff, stop: every hit behind it is at least as new. The answer is the number of hits left.

The picture below runs the same example. Red shades the seconds up to the cutoff. Watch it grow to the right. The hits inside it leave from the front, and their dots are crossed out.

<figure data-figure="drop-old"></figure>

New hits join at the back and old ones leave from the front, which is a queue. In code it is often a double-ended queue, or deque. The stretch of time that moves forward with the queries is called a sliding window.

### Why it's correct

A dropped hit was at or before a cutoff, and no later cutoff is smaller. So it could never have counted again. Every hit still kept is after the cutoff, because the front is and the rest are no older. None is later than the query, because timestamps never decrease. So the hits kept are exactly the ones that count.

Two near-misses break this:

- **Keeping the hit that is exactly 300 seconds old.** Record a hit at 1 and ask at 301. The cutoff is 1, and the hit is not after it, so the answer is 0. Drop with `<=`, not `<`.
- **One count for each fixed block of 300 seconds.** Record hits at 299 and 301, then ask at 301. The hits fall in different blocks, but both came in the last 300 seconds. The answer is 2, not 1.

### Cost

One query can drop many hits. In the last query above it drops two. But each hit joins once and is dropped at most once, so all the drops together cost no more than all the hits. Each call is O(1) on average over the whole run, which is called amortized O(1).

The space is O(h) at worst, when no hit gets old enough to drop. The JavaScript code moves an index past old hits and leaves them in the array, so it always holds all `h`.
