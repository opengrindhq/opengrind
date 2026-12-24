## Shift each element into place

The smallest value may sit at the far end of the array. It has to reach the first slot, and no value may be lost on the way.

### One swap is not enough

A first idea is one pass from left to right, swapping any value that is smaller than its left neighbor. The picture below tries it on `[3, 2, 1]`.

<figure data-figure="one-swap"></figure>

The 1 needs to move two slots, and it gets one. A value has to keep moving left until nothing bigger is in front of it.

### Grow a front that is in order

Suppose the front of the array is already in order. To add the next value, find where it belongs in the front and put it there. The front is now one value longer, and still in order.

The front can start as the first value alone, since one value is always in order. So insert the second value, then the third, and so on to the end. This is insertion sort.

The picture below shows the first example after each pass. Find the orange value in one row, then look for it in green in the row below.

<figure data-figure="front-grows"></figure>

### Make room for the value

The front has no empty slot, so we must open one. Save the new value in a variable, `key`. Its own slot can now be written over.

Then walk left through the front. While a value is bigger than `key`, copy it one slot right. Each copy fills the free slot and frees the one it came from.

Stop at the first value that is not bigger, or at the start of the array. Drop `key` into the free slot. The picture below shows every write on the same example.

<figure data-figure="make-room"></figure>

### Why it is correct

The front is in order. So once one value is not bigger than `key`, no value before it is bigger either, and the walk can stop. Every value in the front after the free slot is bigger than `key`. So the front is in order again after the drop.

No value is lost, because each write lands on a slot whose value is already saved. The first one is in `key`, and every later one was just copied right.

Two slips are common:

- Stopping the walk before position 0. On `[2, 1]` the 2 is never compared, and the array stays as it was.
- Not saving `key` first. On `[8, 6, 9, 4, 1]` the first copy writes 8 over the 6, and the 6 is gone.

Compare with "bigger", not "bigger or equal". Then equal values never pass each other, so they keep their order. A sort that does this is called stable.

### Cost

An array in reverse order is the worst case. The value at position `i` has to pass all `i` values in front of it. That is 1 + 2 + ... + (n - 1) copies, about n²/2, so the time is O(n²). For 5,000 values it is about 12.5 million copies, which is fast enough here.

On an array already in order, each value is compared once and nothing moves. That takes O(n) time. An array that is nearly in order is close to that.

Only `key` and two positions are stored, so the extra space is O(1).
