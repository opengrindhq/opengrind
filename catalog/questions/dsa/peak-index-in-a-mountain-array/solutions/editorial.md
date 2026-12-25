## Test every position

The peak is easy to spot in a drawing. Code sees one value at a time, and a value alone doesn't say whether it is the highest.

The simplest way is to test each position against the definition. Do the values before it climb all the way up to it? Do the values after it fall all the way to the end? The first position that passes both tests is the peak.

The picture below runs this on the fourth example. Watch the blue values: every test reads the climb again from the start.

<figure data-figure="test-each"></figure>

It is correct, because only the peak has a climb before it and a fall after it. But a peak near the end of 100,000 values means about 5 billion comparisons. That is O(n²) time and O(1) space.

## Stop at the first fall

We don't need to read the climb again. If we walk from the left and the list has climbed all the way here, the values before this one are already checked.

So compare each value with the one after it. While the next value is higher, the list is still climbing. The first value with a lower one after it is the peak.

<figure data-figure="scan"></figure>

The input is always a mountain, so the list never climbs again after that first fall. Nothing past it needs a look.

Each look rules out only one value, so this is O(n) time and O(1) space. The question asks for O(log n). One look must rule out about half of what is left.

## Binary search on the slope

The walk only ever learned one thing from a look: is the next value higher or lower? That answer says which side of the peak we are on, from any position. We don't have to start at the left.

<figure data-figure="two-sides"></figure>

So look in the middle. Keep two positions, `lo` and `hi`, around the cells that can still be the peak. At first that is the whole list. Compare the value at the middle, `mid`, with the one after it:

- **The next value is higher.** The list is still climbing, so the peak is after `mid`. Move `lo` to `mid + 1`.
- **The next value is lower.** The peak is at `mid` or before it. Move `hi` onto `mid`.

Stop when `lo` and `hi` meet. That cell is the peak.

This is binary search. The list isn't sorted, but the answers are in order: higher at every position up to the peak, then lower. We are searching for the first "lower".

The picture below runs it on the fourth example. The walk took five looks to reach 15, and this takes three.

<figure data-figure="halve"></figure>

### Why the peak is never lost

Each look crosses out only cells that can't be the peak. A cell with a higher value after it isn't the highest. A cell after a fall has a higher value before it. So the peak is always between `lo` and `hi`, and the last cell left must be it.

While `lo` is below `hi`, `mid` rounds down, so `mid` is below `hi` and `mid + 1` is always inside the list.

### The trap: dropping the middle

After a fall, it is tempting to move `hi` to one before `mid`. But `mid` may be the peak. On 1, 3, 8, 6, 2 the first middle is 8, the peak itself. The picture below runs that version.

<figure data-figure="drop-trap"></figure>

It returns 1, and the answer is 2.

### Cost

Each look halves the range, so 100,000 values need at most 17 looks. That is O(log n) time. Only a few positions and values are kept, so space is O(1).
