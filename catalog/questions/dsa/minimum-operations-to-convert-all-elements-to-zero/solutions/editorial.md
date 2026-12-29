## Clear the smallest first

One operation can clear many copies of a value at once. But every operation leaves zeros behind, and a part of the row that holds a 0 has 0 as its smallest value. So the order matters.

Take `[3, 1, 2, 1]`. Clear the 3 and the 2 first, and the two 1s end up with a zero between them. They now need one operation each, 4 in all. Clear the 1s first, with one operation on the whole row, and the total is 3.

So start with the smallest value. One operation on a whole stretch clears every copy of it. The new zeros cut the stretch into smaller ones, and each is solved the same way.

The picture below draws each number as a column. An operation on the value 2 is then a flat bar at height 2. It covers a stretch where every column is at least that tall. Watch one bar appear for each operation.

<figure data-figure="bar-by-bar"></figure>

### Cost

Every split reads its stretch again. In a row that only climbs, such as 1, 2, 3, 4, each operation clears one number and leaves the rest to be read again. For `n` numbers that is O(n²) time. The row's copy and the list of stretches take O(n) space.

## Monotonic stack

We only need the number of bars, so we don't have to make the operations. The question becomes: when do two equal numbers share a bar?

<figure data-figure="share-or-split"></figure>

They share exactly when nothing smaller stands between them. One pass can check that, if it remembers which values are still open: the ones with nothing smaller after them so far.

For each number `x`, do two things:

- Close every open value larger than `x`. Its bar can't cross a column this short.
- If `x` is still open from before, it joins that bar for free. If not, and `x` isn't 0, it opens a new bar and adds one operation.

The open values always rise from oldest to newest, because a new number first closes everything larger. So the only ones to look at are at the newest end. A list used only at its end is a stack, and one kept in order like this is called a monotonic stack.

The picture below reads the same row once. Watch each bar grow while its value is open, and stop where a column is too short. A bar now starts at the first copy of its value, not at the edge of a stretch. There are still five.

<figure data-figure="left-to-right"></figure>

### Why the count is right

**Fewer can't work.** Different values need different operations. So do two copies with something smaller between them, because that smaller number is in every part holding both. Each bar therefore needs an operation of its own.

**The count is enough.** Make the operations from the smallest value up. When a bar's turn comes, nothing smaller stands inside it and none of it has been cleared. So one operation clears every copy of its value.

### The mistakes to avoid

Counting the distinct values misses the splits. On `[1, 0, 1, 0, 1]` it says 1, but the answer is 3.

Skipping a 0 before it closes the open values gives the same wrong 1. A 0 adds no operation, but it still ends every bar.

### Cost

Each number is opened at most once and closed at most once. So the whole pass is O(n) time, even though one number may close many. The stack can hold every number of a climbing row, so it takes O(n) space.
