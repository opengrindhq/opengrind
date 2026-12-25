## Flip the bits one at a time as text

Flipping a bit is easy. The hard part is knowing where to stop: a stored integer has zeros in front of its highest `1`, and those must not flip.

Text settles that at once. Write `n` in binary and you get exactly its bits, with no leading zeros. Go through them, write the opposite of each, and read the new text back as a number.

The picture below runs this on 12. Watch the bottom row fill.

<figure data-figure="text-flip"></figure>

This is correct because every bit is visited once and none is added. Even 0 works, since its text is `0`, which flips to `1`.

There is one step for each bit, so the time is O(log n). Below 10^9, `n` has at most 30 bits. The two texts are as long as the binary form, so the space is O(log n).

## Flip every bit at once

The text is only there to flip the bits one by one. One operation on the numbers themselves can flip them all.

That operation is XOR. It compares two numbers column by column, and writes `1` where the bits differ and `0` where they match. So XOR with `1` turns a bit into its opposite, and XOR with `0` leaves it alone.

We need a number with a `1` under every bit of `n` and a `0` everywhere else. That is a run of ones exactly as long as `n`, usually called a mask.

To build it, find the smallest power of two above `n` by doubling 1. In binary it is a single `1`, one column to the left of the highest `1` of `n`. Take one away, and that `1` becomes a row of ones filling every column to its right.

The picture below does this for 12. Watch the grey column, which is not part of `n`.

<figure data-figure="all-at-once"></figure>

Each bit of `n` meets a `1`, so it flips. Each leading zero meets a `0`, so it stays. Nothing is missed, and nothing extra changes.

### Why zero needs its own line

For any other `n`, the power of two stands one column left of the bits. The smallest power of two above 0 is 1, which stands in the only column there is. Take one away and no `1` is left, so nothing flips. The picture below shows the wrong answer this gives.

<figure data-figure="zero-lost"></figure>

So the code returns 1 for `n = 0` before anything else.

### Why not simply NOT

Most languages have a NOT operator, `~n`, which flips every bit an integer stores. That includes all the leading zeros, so `~12` is -13, not 3. The run of ones is what limits the flip to the bits of `n`.

### Cost

Finding the power of two by doubling takes one step for each bit, so the time is O(log n). That is the same as the text version. What we save is the text: a few numbers are stored, so the space is O(1).
