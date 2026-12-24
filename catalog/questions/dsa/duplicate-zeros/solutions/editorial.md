## Insert a copy after each zero

Every zero needs a second slot, but there are no spare slots. To make room, the values after it have to move, and some of them drop off the end.

The simplest way lets the array grow for a while. Go from left to right and insert a second zero right after each zero. Then cut the array back to its first length.

The picture below does this on the last example. Watch the tinted values shift at each insert.

<figure data-figure="insert-copies"></figure>

The answer is right. But each insert shifts every value behind it, so a value with many zeros before it moves many times. An array full of zeros takes O(n²) time. The array can grow to twice its length before the cut, so the extra space is O(n).

One thing in that picture is worth keeping. Just before the cut, the list is the final layout: `n` slots, plus one for each zero.

## Fill from the back

We would like to move each value once, straight to its final slot, with no extra array. The tempting way is to go from the front and write each copy into the next slot.

<figure data-figure="from-front"></figure>

The first copy destroys the 7 before anyone has moved it. Values only ever move right, so a write from the front lands on values still waiting.

So write in the other direction. The last value moves first, and its old slot is then free for the values before it.

To know where the last value goes, count the zeros first. The final layout has `n + zeros` slots, so its last slot is `n + zeros - 1`. Keep two positions:

- `src` is the value being read. It starts on the last value.
- `dst` is the slot being filled. It starts on the last slot of the final layout.

A zero fills two slots, and any other value fills one. A slot at `n` or later is past the end, so nothing is written there.

In the picture below, compare the gray slots with the zeros still waiting.

<figure data-figure="from-back"></figure>

Walking one array with two positions like this is called two pointers.

### Why nothing is lost

The free slots are the ones after `src`, up to `dst`. At the start there is one for each zero in the array.

A plain value fills one free slot and leaves its own slot free, so the number stays the same. A zero fills two and leaves one, so the number drops by one. There is always one free slot for each zero still waiting.

So `dst` never falls behind `src`, and no write lands on a value we have not read. When no zero is left, the two positions meet. The values before that point are already home.

### The zero at the edge

A zero can have one slot inside the array and one outside. The second step above shows it. Each of the two writes needs its own check against the end.

Skipping the whole zero is a common slip. On `arr = [7, 0, 0, 5]` it leaves the 5 in the last slot, where a zero belongs.

### Cost

Counting the zeros is one pass, and the fill is a second. Each value takes at most two writes, so the time is O(n). Only a count and two positions are stored, so the extra space is O(1).
