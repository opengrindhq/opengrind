## Sort everything on every insert

A value can arrive long before its turn. The stream has to keep it, and hand it out on exactly the right call.

The simplest way is to keep every pair that has arrived. On each insert, sort all of them by id and walk from the front. Step over the ids that already went out. Hand out the next id if it is there, then the one after it, and stop at the first gap.

The picture below walks the first example, one call per step. Watch the last insert: it sorts three pairs again to hand out one value.

<figure data-figure="sort-again"></figure>

Each insert sorts everything stored, so it costs O(n log n) time. By the last of 1,000 inserts, that is 1,000 pairs sorted to place a single new one. The stored pairs take O(n) space.

## An array of slots and a pointer

The ids are the whole numbers from 1 to n, so we already know where each value belongs. **Put each value in the slot with its id, and the values are in order without any sorting.**

Only one question is left: which values can go out now? Keep a pointer, `next_id`, on the smallest id that has not gone out. If its slot is empty, nothing can go out, because every later id must wait for it. If its slot is filled, hand out the value and move the pointer one slot on. Repeat until the slot is empty or the ids run out.

The picture below makes the same calls. Watch where `next_id` stops after each insert.

<figure data-figure="wait-in-place"></figure>

One insert can let a whole run of values go out. In the next picture, ids 2 to 6 arrive before id 1. Each step is one pass of the loop inside the last insert.

<figure data-figure="whole-run"></figure>

### Why it's correct

Every id before `next_id` has gone out, and the slot at `next_id` is empty between calls. So a new value can only let something go out when it fills that one slot. The loop then takes every filled slot up to the first gap, which is exactly the run that is ready. The pointer never moves back, so no value goes out twice.

Two near misses break this. The first hands out only the value that just arrived. On `gap-then-flood`, five values came early, and all five are lost.

<figure data-figure="lost-values"></figure>

The second returns everything that has gone out so far, not just this call's run. On `increasing-run`, the second insert returns the first value again.

<figure data-figure="repeated-values"></figure>

One more slip hides in the loop. After the last value goes out, `next_id` is n + 1. The loop must check for that before it reads a slot.

### Cost

An insert writes one slot, and the pointer passes each id once in the stream's whole life. So n inserts cost O(n) time in total, or O(1) each on average. A single insert can still be slow: it takes O(n) when all n values go out at once. The array has n + 1 slots, so that an id is its own position and slot 0 stays unused. That is O(n) space.
