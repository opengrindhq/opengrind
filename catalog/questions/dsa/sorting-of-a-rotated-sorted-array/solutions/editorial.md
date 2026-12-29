## Try every start

The sorted list is all there in `nums`, but it doesn't begin at the front. We don't know where it begins.

The simplest way is to try every position. Write the list out from there to the end, then add the values that came before it. If the row never falls from one value to the next, it is the sorted list.

The picture below does this on the fourth example. Watch where the red pair sits in each row.

<figure data-figure="every-start"></figure>

It is correct, because one of the starts must give the sorted list back. But there are `n` starts, and each takes up to `n` steps to write and read. That is O(n²) time, about 100 million steps for 10,000 values in the worst case. The row being tried takes O(n) space.

The rows show the waste. It is the same fall every time, one place nearer the front. The first row already told us where it was.

## Scan for the drop

The shift cut one sorted list in two and put the back part first. So `nums` is two climbing runs, side by side. Inside a run nothing falls. **A value can fall only where the two runs meet, and the second run begins with the first value of the sorted list.**

So one scan is enough. Compare each value with the one before it, and stop at the first fall. The picture below draws the values as columns, so you can see the two climbs.

<figure data-figure="find-drop"></figure>

Now write the answer. Read from the start to the end, then carry on from the front. In code the position is `(start + k) % n`. The remainder `% n` takes off a full length once we go past the end. Watch the reading jump to the front in the picture below.

<figure data-figure="read-round"></figure>

### Why it is correct

If there is a fall, it is where the old end meets the old beginning. Reading from there gives the back run after the front run, which is the sorted order.

If nothing falls, the list is already in order. `start` stays 0, and the same loop copies the list as it is. That covers a shift of zero, a single value, and a list where every value is equal.

### Traps

- **Stopping one short.** On `[4, 5, 6, 8, 9, 1]` the only fall is the last comparison. A scan that leaves it out returns the list unchanged.
- **Starting from the first smallest value.** On `[1, 2, 3, 4, 1]` the smallest value is at both ends. Its first copy is at position 0, so nothing moves. The fall is at position 4.
- **Counting equal neighbours as a fall.** On `[2, 2, 1]` a test of `<=` stops at the second 2 and returns `[2, 1, 2]`.

### Cost

The scan makes at most `n - 1` comparisons, and the copy makes `n` steps. That is O(n) time. The new list takes O(n) space.

Sorting `nums` from scratch also works, in O(n log n) time. It ignores that the list is nearly in order already.

Binary search can find the smallest value faster when no value repeats. It doesn't help the total here, because writing out `n` values is O(n) anyway.
