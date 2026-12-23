## Extend every starting point

One smallest value is easy to find, but an array has a piece for every start and every end. We need all of their smallest values.

The simplest way is to visit every piece. Fix a start and take in one more value at a time. Only a smaller value can change the smallest one so far, so each piece takes one comparison.

The picture below does this on the fourth example. Its grid has a cell for every piece: the row is the start, the column the end.

<figure data-figure="every-piece"></figure>

It is correct, because no piece is skipped. But 30,000 values have about 450 million pieces. That is O(n²) time and O(1) space, which is too slow.

## Count each value's reach with a monotonic stack

Look at the finished grid. The 5 fills six cells, and they form a block. That is no accident.

**A value stays the smallest until the piece grows into a smaller one.** So 5 has a fixed set of starts and a fixed set of ends, and any of those starts goes with any of those ends. If we know the two counts, one product adds the whole block: `value × left × right`.

### Count the starts

A value's starts reach back to the nearest smaller value before it. Scanning back from every position can cost O(n²), so keep a stack of the values that could still stop a later one.

When a value arrives, pop everything that is not smaller than it. The new value is as small and closer to all that follows, so those can never matter again. What is left on top is the nearest smaller value. In the picture below, watch the second 7 pop the first and then stop at 5.

<figure data-figure="left-reach"></figure>

The values on the stack always rise from bottom to top. That is why it is called a monotonic stack.

### Count the ends

The ends are the same walk from the other side, with one difference. Two equal values in one piece would both claim it. So on this side an equal value stops the reach too, and only larger ones are popped. The later 7 then owns every piece that holds both.

<figure data-figure="right-reach"></figure>

### Add up the blocks

Now multiply each value by its two counts. Each step below settles one block of the same grid.

<figure data-figure="owned-blocks"></figure>

### Why every piece is counted once

Take any piece and its rightmost smallest value. Nothing before it in the piece is smaller, and nothing after it is smaller or equal. So the piece's start and end are both within that value's reach, and no other value in the piece can claim it. The blocks cover the grid with no gap and no overlap.

The tie rule needs exactly one side. On `arr = [30000, 30000]` the answer is 90000:

- **Equal values stop neither side.** Both claim the pair, and the code returns 120000.
- **Equal values stop both sides.** Neither claims the pair, and the code returns 60000.

### Cost

Each position is pushed once and popped at most once in each pass. So this is O(n) time, even when one arrival pops many. The two counts and the stack take O(n) space.

The sum can reach about 1.35 × 10^13 before the modulo. In C++ and Java, keep it in a 64-bit integer.
