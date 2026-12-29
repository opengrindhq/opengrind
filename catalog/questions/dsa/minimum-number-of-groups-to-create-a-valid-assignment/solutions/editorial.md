## Try each smallest box size

Big boxes mean few boxes. But every box must be nearly the same size, and one number may not split into the sizes another number likes.

The order of the balls doesn't matter, only how many each number has. So count them first. A hash map, a table that finds a number's entry in one step on average, does it in one pass.

We could then try every way to split every count. There are far too many ways. What cuts them down?

### Fix the smallest box

Say the smallest box holds `size` balls. Then every box holds `size` or `size + 1`. Now the numbers no longer affect each other: each one just needs its own fewest boxes.

A box holds at most `size + 1`, so a number needs at least `count / (size + 1)` boxes, rounded up. Put `size` balls in each of those boxes. The balls left are spare, and each box has room for one more.

The picture below does this for the first example, at size 1 and then at size 2. Watch the spare balls go on top.

<figure data-figure="two-sizes"></figure>

### When a size doesn't fit

Sometimes the balls run out before every box has `size`. Take 5 balls and size 3. One box holds at most 4, so we need two boxes. Two boxes of 3 need 6 balls, and we have only 5. More boxes would need even more balls. So this size is impossible, whatever the other numbers do.

### Try them all

Which size is best? The rarest number sets the limit. Its balls fill at least one box, so the smallest box can't hold more than that number has. So we try each size from 1 up to the rarest count, and keep the smallest total.

Watch size 3 in the fourth example. It fails, but size 4 works and wins.

<figure data-figure="every-size"></figure>

### Why it's correct

Any valid answer has a smallest box, and we try its size. At that size, no number can use fewer boxes than we count. So no valid answer beats our best total. Every total we keep comes from boxes we can really fill.

### The traps

- **Using only the rarest count as the box size.** With nine 1s and four 2s, boxes of 4 leave one ball alone. This shortcut counts 4 boxes, but 5, 4 and 4 balls make 3.
- **Stopping at the first size that fails.** In the fourth example that returns 4, from size 2. Size 4 gives 2.
- **Rounding down.** Two equal balls at size 2 would need `2 / 3` boxes, which rounds down to 0. The balls still need a box.

The picture below runs the first of these.

<figure data-figure="rarest-only"></figure>

### Cost

Let `n` be the number of balls and `d` the number of different numbers. Counting takes O(n) time on average. Each size then looks at `d` counts at most.

The number of sizes is the rarest count. Every number has at least that many balls, so sizes times `d` is at most `n`. The whole thing takes O(n) time, and O(d) space for the counts.
