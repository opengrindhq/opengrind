## Pick the smallest each pass

The smallest value belongs in the first slot, but it may be anywhere in the array. And that first slot already holds a value we must not lose.

### Fill one slot

Start with slot 0. Look at every value and remember where the smallest one so far is. Nothing moves during this scan, because a smaller value may still come.

After the last value, we know the smallest. Swap it with the value in slot 0. The swap loses nothing: the old value just moves to the slot the smallest came from.

Slot 0 is now finished, so leave it alone. Fill slot 1 in the same way, looking only at the values after slot 0. Then slot 2, and so on. This is selection sort.

The picture below runs it on `[4, 3, 1, 2]`. Watch how many values `j` looks at before each swap.

<figure data-figure="scan-and-swap"></figure>

### See the finished front grow

The next picture runs the first example, one whole pass per step. Find the orange value in one row, then look for it in green in the row below.

<figure data-figure="front-grows"></figure>

In the second pass, the smallest value left is already in its slot. The code swaps it with itself, which changes nothing.

### Why it is correct

Each pass puts the smallest value left into the next slot. So every value after a finished slot is at least as big as the one in it. The next pass picks from those values, so the finished slots stay in ascending order.

The last slot needs no pass. When one value is left, nothing remaining is smaller, so it is already in place. That is why the outer loop stops at `n - 1`.

### Look at the last value too

The scan is different: it must reach the last slot. It is easy to stop both loops at `n - 1`. The picture below shows what that does to `[8, 3, 6, 1]`.

<figure data-figure="stops-short"></figure>

### Cost

The first pass compares `n - 1` pairs of values, the next `n - 2`, down to 1. That adds up to `n(n - 1)/2`, so the time is O(n²). For 100 values it is 4,950 comparisons, which is fast enough here.

An array already in order takes just as many. A pass can't know it has the smallest value until it has looked at all of them.

There is only one swap per pass, so at most `n - 1` swaps in all. That is the strong point of selection sort: few writes.

It stores three positions and one value during a swap, so the extra space is O(1).

One warning: equal values can change order. On `[2, 2, 1]`, the first swap sends the first 2 past the second one. A sort that can do this is called unstable. With plain numbers you can't see the difference.
