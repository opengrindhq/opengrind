## Recount every placement

The ones can gather anywhere, and any two entries can be swapped. That makes it look as if there are endless ways to try. There are far fewer, because one thing is fixed: the length of the block.

Call the number of ones `t`. The finished block holds all of them and nothing else, so it is exactly `t` long. All we choose is where it starts.

Now price one place for the block. Every zero inside it has to leave. For each zero inside there is a one left outside, so one swap trades the two. **The cost of a place is the number of zeros inside it,** which is `t` minus the ones inside.

So try every start, count the ones in that block, and keep the lowest cost. The picture below does this for `data = [1, 0, 0, 1, 1, 0, 1, 0]`, where `t` is 4. Each row of the grid is one place for the block. Watch the orange zeros: they are the swaps.

<figure data-figure="every-block"></figure>

It is correct, because no place is skipped. But each block is counted from scratch. With 100,000 entries and 50,000 ones, that is about 2.5 billion additions. The time is O(n × t) and the space is O(1).

## Slide one window across the row

Two rows of that grid, one above the other, share almost all their entries. Moving the block one place right brings one entry in and lets one go. **So the new count is the old count, plus the entry that comes in, minus the one that goes out.** Nothing in between is counted again.

A stretch of fixed length that moves along a list like this is called a sliding window. Count the first block in full, then slide.

The picture below runs it on the same row. Watch the two ends of the block. The cost changes only when they differ.

<figure data-figure="slide"></figure>

The cheapest block starts at 3 and holds one zero. Swapping that zero with the one at position 0 finishes the job, so the answer is 1.

### Why nothing is missed

The finished block must be one of these windows, and the slide prices every one. A window can't be filled in fewer swaps than it has zeros, since one swap removes at most one of them. And that many is always enough, since the ones outside match the zeros inside.

With no ones, `t` is 0. The window is empty, every cost is 0, and the code returns 0 with no special case.

### The traps

**Stopping one place early.** The last window ends at the last entry, and it needs a price too. The picture below runs a loop that leaves it out, on `[1, 0, 0, 0, 1, 1]`.

<figure data-figure="stops-short"></figure>

**Always gathering at the front.** The block may sit anywhere. On `[1, 0, 0, 1, 1]`, filling the first three places takes 2 swaps. Filling the last three takes 1.

### Cost

Counting the ones reads each entry once, and so does the slide, with a constant amount of work each time. That is O(n) time. Only a few numbers are kept, so the space is O(1).
