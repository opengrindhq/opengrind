## Mask and shift both halves

Swapping one pair of bits is easy. But `n` can have 30 bits, which is 15 pairs, and every one of them must swap.

### One pair at a time

The direct way is a loop over the pairs. For each pair, read its two bits, then write each one in the other's place.

That is correct, and it is cheap: 15 passes, however large `n` is. But every pass does the same work, a few places further left. That sameness is what we can use.

### Move each half together

Every bit at an even position moves one place right, and every bit at an odd position moves one place left. So one shift can move all the bits that go the same way.

First we must separate the two kinds. A bit mask does that: it is a number whose 1s mark the bits to keep. AND with it keeps those bits and turns the others to 0.

- `0xAAAAAAAA` keeps the even positions, because the hexadecimal digit `A` is `1010` in binary.
- `0x55555555` keeps the odd positions, because `5` is `0101`.

Each hexadecimal digit covers four bits, so eight of them cover 32.

The picture below does this to `n = 45`. Follow the colours: each bit keeps its own from the first row to the last.

<figure data-figure="all-pairs"></figure>

In the code, `evens` and `odds` are the two halves. `down` and `up` are the same halves after their shifts, and OR joins them.

### Why it's correct

After its shift, a bit from an even position sits at an odd one, and a bit from an odd position sits at an even one. So `down` has 1s only at odd positions, and `up` only at even positions. They never meet, and OR keeps every bit of both.

Each bit moved one place towards its partner, so it is exactly where its partner was.

A lone top bit works too. In `n = 1`, position 1 holds a 1 and position 2 a 0. The 1 moves up and the 0 moves down, which gives 2.

### Masks that stop too soon

The masks must be as long as the input. `0xAAAA` and `0x5555` look right on small numbers, but they end at position 16. The test `high-bit-trap` has its only 1 at position 17, and the picture below shows where it is lost.

<figure data-figure="masks-too-short"></figure>

The separating matters as well. Without the masks, `(n >> 1) | (n << 1)` sends every bit both ways. The test `two` should give 1, but that code gives 5.

### Cost

There are two ANDs, two shifts and one OR, whatever `n` is. That is O(1) time, with a few numbers kept, so O(1) space. The loop over 15 pairs is O(1) as well. What we save is the loop, not a better growth rate.
