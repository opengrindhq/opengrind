## Extend every starting point

One largest value is easy to find, but an array has a piece for every start and every end. We need all of their largest values.

The simplest way is to visit every piece. Fix a start and take in one more value at a time. Only a larger value can change the largest one so far, so each piece takes one comparison.

The picture below does this on the fourth example. Its grid has a cell for every piece: the row is the start, the column the end.

<figure data-figure="every-piece"></figure>

It is correct, because no piece is skipped. But 100,000 values have about 5 billion pieces. That is O(n²) time and O(1) space, which is too slow.

## Count each value's reach with a monotonic stack

Look at the finished grid. The number 4 fills eight of the ten cells. We found it eight times, when it only had to be counted.

**A value stays the largest until the piece grows into a larger one.** So each value has a fixed set of starts and a fixed set of ends, and any of those starts goes with any of those ends. If we know the two counts, one product adds all its pieces: `value × left × right`.

Two equal values in one piece need a rule, or both would claim it. We give the piece to the earlier one. So an equal value stops the reach to the left, but not to the right.

### Count the starts

A value's starts reach back to the nearest value before it that is larger or equal. Scanning back from every position can cost O(n²). Instead, keep a stack of the values that could still stop a later one.

When a value arrives, pop everything smaller than it. The new value is larger and closer to all that follows, so it would always stop a later value first. What is left on top is what stops the new value. In the picture below, watch the first 4 pop the 1, and then stop the second 4.

<figure data-figure="left-reach"></figure>

The values on the stack never rise from bottom to top. That is why it is called a monotonic stack.

### Count the ends

The ends are the same walk from the other side, with one difference: equal values are popped too. So the earlier 4 reaches past the later one.

<figure data-figure="right-reach"></figure>

### Add up the blocks

Now multiply each value by its two counts. Each step below settles one block of the same grid.

<figure data-figure="owned-blocks"></figure>

### Why every piece is counted once

Take any piece and its leftmost largest value. Everything before it in the piece is smaller, and nothing after it is larger. So the piece's start and end are both within that value's reach.

Any other value in the piece is stopped before it covers the whole piece. If it is smaller, the largest value stops it. If it is an equal copy further right, the leftmost one stops it. So each piece has exactly one owner.

The near-miss below lets equal values reach past each other on both sides. It runs on `nums = [2, 2]`.

<figure data-figure="tied-claims"></figure>

Stopping at equal values on both sides fails the other way. Neither 2 claims the pair, and the code returns 4 instead of 6.

### Cost

Each position is pushed once and popped at most once in each pass. So this is O(n) time, even when one arrival pops many. The two counts and the stack take O(n) space.

The sum can reach about 5 × 10^13. In C++ and Java, keep the products and the total in 64-bit integers.
