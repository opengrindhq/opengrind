## Apply each range

One range is easy to apply. The trouble is that a range can cover the whole array, and there can be 100,000 of them.

Start with the direct way. Take the ranges one by one, and add 1 to every position from `l` to `r`. Then look for the largest value.

The picture below runs this on the fourth example, `operations = [[2, 4], [1, 6], [4, 4]]` with 6 positions. Each blue cell is one write. Watch how the number of writes follows the width of the range.

<figure data-figure="write-every-position"></figure>

It does exactly what the question says, so it is correct. But 100,000 ranges over 100,000 positions can need 10 billion writes. That is O(n × m) time, for `n` positions and `m` ranges. The array takes O(n) space.

## Difference array

The value at a position is the number of ranges that cover it. Walk from left to right, and that number changes only where a range starts or has just stopped. Everywhere else it is the same as one position back.

So don't write the values. Write the changes. Keep an array `diff`, where each box says how much a position differs from the one before it. For each range, add 1 at `l` and take 1 away at `r + 1`, the first position past the range.

The picture below does this for the same three ranges. Watch the last step, where two ranges stop at the same place.

<figure data-figure="two-writes"></figure>

Two ranges end at position 4, so box 5 holds −2. That is why we add to a box and never overwrite it.

Now walk the positions once with a total that starts at 0, and add one box at each. The total is the value at that position. We only want the largest, so we keep the best total so far and never store the values.

<figure data-figure="keep-largest"></figure>

The totals are 1, 2, 2, 3, 1, 1, the same as the last line of the first picture. The largest is 3. An array of changes like `diff` is called a difference array. The running total over it is a prefix sum: the sum of every box up to this one.

### Why the total is right

Take one range and one position. Before `l`, the range has added nothing to the total. From `l` to `r`, it has added 1. Past `r`, it has added 1 and taken it away, which makes 0. So the total counts exactly the ranges that cover the position.

The walk meets every position, so it meets the largest value too. The last total isn't enough: here it is 1, because the ranges that made 3 had already stopped.

### Where to take it away

Position `r` is still in the range, so the 1 must go one position later. The picture below takes it away at `r` instead, on `operations = [[2, 2], [2, 2], [3, 4]]` with 4 positions. Watch position 2.

<figure data-figure="stop-too-early"></figure>

A range can also end at position `n`, and then `r + 1` is past the array. So `diff` has `n + 2` boxes, numbered 0 to `n + 1`. Box 0 is never used, because positions start at 1. Box `n + 1` is written but never read.

### Cost

Each range makes two writes, however wide it is. The walk then reads each position's box once. That is O(n + m) time. The `diff` array takes O(n) space.
