## Scan every interval for each end

Each interval needs the smallest start that is at or after its end. The intervals come in no order, so that start could be anywhere in the list.

The simplest way is to look at all of them. For each interval, go through every start. Skip the ones before its end, and keep the smallest of the rest.

The picture below does this on the fourth example. Watch the shaded part of the line. An interval can only be the partner if it starts there.

<figure data-figure="every-start"></figure>

This is correct, because no start is skipped. But 20,000 intervals need 400 million comparisons. That is O(n²) time. Beyond the answer, it needs O(1) space.

The waste is that every interval looks through the same starts again, and learns nothing from the looks before it.

## Sort the starts and search for each end

Put the starts in order, from smallest to largest. Now take one end. Once a start reaches it, every start to the right reaches it too, because those are larger.

So the starts that are too early sit together on the left, and the ones that reach the end sit together on the right. The partner's start is the first one on the right side.

The picture below shows the fourth example both ways. Watch where the blue and green starts sit in each row.

<figure data-figure="tail"></figure>

One sorted list serves every interval. Beside each start we keep the index of the interval it came from, because the answer needs that index.

Now we only need the place where the right side begins. Test the middle start.

- If it reaches the end, the first one is there or earlier.
- If it is too early, the first one is later.

Either way, about half the places are gone. Repeating this until one place is left is called binary search.

The picture below runs it for each interval in turn. The lower row holds every place where the first start could still be.

<figure data-figure="search"></figure>

Checking every start would take 16 looks here, and the searches take 9. With 20,000 intervals, one search takes at most 15 looks.

### Why it's correct

Every start before `lo` is known to be too early. Every start from `hi` on is known to reach the end. A middle start that reaches the end may be the first, so `hi` stops on it. One that is too early can't be, so `lo` moves past it.

When the two meet, no start is unknown. The first one that reaches the end is right there.

`hi` starts at `n`, one past the last start, because an interval may have no partner. Then `lo` ends at `n`, and the answer is `-1`. If `hi` started at the last index, `single-high` would return `[0]` instead of `[-1]`.

### Three traps

**The first start that is far enough.** In the order given, it may not be the smallest one. On `first-fit-trap`, interval 0 ends at 2. Interval 1 starts at 5, but interval 2 starts at 3, so the answer is 2.

**A start equal to the end.** It counts, so only starts with `start < end` are too early. With `<=`, the test `self-match` returns `[-1]`, but the interval is its own partner.

**The place in the sorted list.** The search gives a place among the sorted starts, not an index in `intervals`. Return `order[lo]`, not `lo`. The test `shuffled-order` catches this.

### Cost

Sorting takes O(n log n) time. Each of the `n` searches takes O(log n), so the total is O(n log n) time. The sorted starts and their indices take O(n) space.
