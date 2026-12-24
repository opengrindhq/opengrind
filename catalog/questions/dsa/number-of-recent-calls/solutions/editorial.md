## Scan every earlier request on each ping

Adding a request is easy. The hard part is that old requests stop counting as time passes. One running total can't tell which ones those are, so we also need to know when each request came.

The simplest way is to store every time. For a ping at `t`, the range starts at `t - 3000`. Go through all the stored times and count those at the start or later. None can be after `t`, because `t` is the latest time so far.

The picture below runs the fourth example, one ping per step. Watch the grey requests in the stored row: they are too old, and the ping checks them anyway.

<figure data-figure="recount"></figure>

Every answer is right. But nothing is ever thrown away, so each ping costs more than the last.

With `n` pings so far, a ping takes O(n) time. The space is O(n).

## Keep the times in order and binary search for the range start

The grey requests were not scattered through the row. Times only grow, so the stored row is always in order, and the old requests form one block on the left.

So we don't need to check them one by one. We only need the place where the old block ends. The count is everything stored, minus that block.

The picture below runs the same pings. Watch the marker: it points at the first request in range.

<figure data-figure="split"></figure>

A list in order can be searched by halves, which is binary search. Look at the middle time. If it is too old, the first one in range is further right. If not, it is this one or one further left. Each look halves what is left.

A ping takes O(log n) time. The space is still O(n), because the old requests stay in the list.

## Drop expired times from the front of a queue

The start of the range is `t - 3000`, and `t` only grows. So the start never moves back. A request that is too old now is too old for every later ping, and we can drop it for good.

It is also easy to find. Requests arrive in time order, so the oldest one we keep is always at the front.

So each ping adds its time at the back, then looks only at the front. While the front is before the start, drop it. When the front is in range, stop: every request behind it is later. The answer is how many are left.

The picture below runs the same pings. Watch the red part grow to the right. The requests inside it leave from the front, and their dots are crossed out.

<figure data-figure="drop-old"></figure>

Adding at the back and removing from the front is a queue. In code it is often a double-ended queue, or deque. The stretch of time that moves forward with the pings is called a sliding window.

### Why it's correct

A dropped request was before the start of some range, and no later range starts earlier. So it could never have counted again. Every request still kept is in range, because the front is and the rest are later. So the requests kept are exactly the ones that count.

Two near-misses break this:

- **Leaving out the edge.** Ping at 100, then at 3100. The range starts at exactly 100, so the answer is 2. Drop with `<`, not `<=`.
- **Dropping at most one request per ping.** Ping at 10, 20, 30, 40, then 3050. All four early requests are too old at once, so the answer is 1. Use `while`, not `if`.

The front is always safe to read. The new time is added first, and it is never too old for its own ping.

### Cost

One ping can drop many requests. In the example, the ping at 4200 drops two. But each request joins once and is dropped at most once, so all the drops together cost no more than all the pings. That makes a ping O(1) on average over the whole run, which is called amortized O(1).

The times are different integers, and a range covers 3001 of them, both ends included. So at most 3001 requests are left after a ping, however long the counter runs. The space is O(1).

The JavaScript code is the exception. It moves an index past old requests and leaves them in the array, so its space is O(n).
