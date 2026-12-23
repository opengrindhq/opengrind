## Min-heap over a window of k + 1

Every value is close to its sorted spot, but you don't know which way it has to move, or how far.

You could sort the whole array. That takes O(n log n) time and never uses the promise about `k`. The promise should let us look at only a few values at a time.

### Fill one slot at a time

Think of the sorted output as a row of empty slots. Slot 0 takes the smallest value of all. Where could that value be now?

It is at most `k` places from slot 0. So it is somewhere in positions 0 to `k`, which is `k + 1` values. The picture below keeps those and crosses out the rest.

<figure data-figure="first-slot"></figure>

The same question works for the next slot. Its value can be one position further along, at `k + 1`. So we read one more value, and again take the smallest one we haven't written.

This gives a simple loop. Keep the values that have been read but not written. Write the smallest, read one more, and repeat.

Finding the smallest by checking all `k + 1` waiting values would cost O(n × k) in total. With `n = 5000` and a large `k`, that is slower than sorting. A min-heap is a structure that keeps its smallest value in front. Taking that value out, or putting a new one in, takes O(log k) steps.

The picture below runs this on the fourth example. Watch the 20 and the 40. Each is read just before the slot it belongs in is filled.

<figure data-figure="waiting-values"></figure>

Once the array runs out, there is nothing left to read. The values still in the heap fill the last slots, smallest first.

### Why it's correct

Take any slot. Its value is at most `k` places further along, so it has already been read. It wasn't written to an earlier slot, so it is still in the heap. It is also the smallest value not written yet, so it is the one in front.

The heap must start with `k + 1` values, not `k`. Positions 0 to `k` include both ends. The picture below runs the same example with one value fewer.

<figure data-figure="one-short"></figure>

Slot 1 takes 30 while the 20 is still unread. The smallest test that catches this is `arr = [2, 1]` with `k = 1`. A heap of one value writes the 2 first.

### Cost

Each value goes into the heap once and comes out once. The heap never holds more than `k + 1` values, so each move costs O(log k). That is O(n log k) time. The heap takes O(k) space, not counting the output.

When `k` is close to `n`, the heap holds nearly everything. The cost is then the same as a full sort, never worse.
