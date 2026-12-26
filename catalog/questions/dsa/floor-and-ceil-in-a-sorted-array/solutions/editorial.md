## Scan every value

Two values around `x` have to come out of one array, and either may be missing. When `x` is in the array, both answers are `x`.

The simplest way is to read every value from left to right. Each value at most `x` replaces the floor. The first value at least `x` becomes the ceiling and is never replaced.

The picture below runs this on the first example, with `x = 12`. Watch how each new floor replaces the old one, while the ceiling is set only once.

<figure data-figure="scan"></figure>

This is correct because the array is sorted. The last value at most `x` is the largest one, and the first value at least `x` is the smallest one.

Every value is read once, so 100,000 values take 100,000 reads. That is O(n) time. Two numbers are kept, so the space is O(1).

## Search for the first value at least x

Ask of every value: is it below `x`? In a sorted array the answers go from yes to no once, and never back. The picture below colours yes orange and no blue.

<figure data-figure="boundary"></figure>

Both answers sit where the colour changes. So we only need to find the first blue value.

One read can settle a whole side. If a value is orange, everything before it is orange. If it is blue, everything after it is blue. So we read the middle of the part we don't know yet, and colour at least half of it at once. If two values share the middle, we read the later one.

The picture below does this on the same example. Everything before `lo` is orange, and everything from `hi` on is blue. Watch the white part between them shrink to nothing.

<figure data-figure="halve"></figure>

Two reads were enough, where the scan needed five. This method is called binary search. The position it finds, the first value at least `x`, is the lower bound of `x`.

### When x is in the array

Then the first blue value is `x` itself, so the floor is `x` too. The picture below runs the second example, where 6 appears twice.

<figure data-figure="exact"></figure>

Without this check, the floor would be 3, the value before the first 6.

### When an answer is missing

- If every value is blue, `lo` ends at position 0, and nothing comes before it. So unless the value there is `x`, the floor is -1. The third example shows this.
- If every value is orange, `lo` ends just past the last position. There is no first blue, so the ceiling is -1. The floor is the last value. The test `above-all` checks this.

So `hi` must start just past the end, not on the last value.

### Why it's correct

An orange middle is not the first blue, so `lo` moves past it. A blue middle may be the first blue, so `hi` stops on it. The colours on both sides are therefore always right. The middle is always white, so each read colours at least one more value, and the loop ends. When no white is left, `lo` is at the first blue.

### The trap: greater than x

It is tempting to take the ceiling as the first value greater than `x`. The picture below runs that wrong scan on the test `exact-middle`.

<figure data-figure="strict"></figure>

The ceiling may be equal to `x`, so the comparison has to be "at least".

### Cost

Each read leaves at most half of the white part. So 100,000 values need at most 17 reads, which is O(log n) time. Only a few positions are kept, so the space is O(1).
