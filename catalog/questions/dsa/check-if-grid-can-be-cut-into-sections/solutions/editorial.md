## Try every pair of lines

A line must miss every block on the board, and you need two such lines at once.

Take one direction at a time: two level (horizontal) lines, or two upright (vertical) ones. A valid line can slide back until it touches the far edge of a block behind it, and it still cuts nothing. So the far edges are the only spots worth trying. For each pair of them, put every block into one of the three strips. The pair fails if a line cuts a block, or if a strip stays empty.

The picture below runs this on the third example. Watch for the two ways a pair can fail.

<figure data-figure="every-pair"></figure>

This is correct, but slow. With m blocks there are up to m(m − 1) / 2 pairs in each direction, and each check reads up to m blocks. That is O(m³) time. The list of edges takes O(m) space. At 100,000 blocks this is far too slow.

## Count the places where a line fits

You don't need to test lines two at a time. One line fits or fails on its own, whatever the other line does. So count the places where a line fits.

Going from left to right, only the x range of a block matters. Meet the blocks in the order they start, and keep one number: the furthest end so far. If the next block starts at or after that end, a line fits just before it. That is one place. Then do the same from bottom to top, with the count back at 0.

The picture below walks the first example. Watch the grey area, which is as far as the earlier blocks reach.

<figure data-figure="walk"></figure>

### Why it never misses

At a counted place, every earlier block has ended. Every later block starts no earlier than this one, because of the order. So the line cuts nothing.

It works the other way too. Take any valid line, and the first block that starts at or after it. Every earlier block starts before the line and isn't cut, so it has ended by the line. The walk counts a place there. A valid pair has a block between its two lines, so it gives two different places.

Two places make three strips. The first block is before the first place, and the last block is after the second. The block that gave the first place lies between them. So no strip is empty.

### Two places in the same direction

One line makes only two strips. A place in each direction doesn't help either, because an upright line and a level line are not a valid pair. The third example has exactly that.

<figure data-figure="one-each-way"></figure>

The test `trap-one-gap` catches code that stops at one place. The test `trap-vertical-only` catches code that never looks from left to right.

### Looking back one block is not enough

It is tempting to compare each block only with the one just before it. But a long block met earlier may still be in the way. The picture below shows the test `trap-consecutive`, where this goes wrong.

<figure data-figure="neighbours-only"></figure>

The furthest end so far fixes this, because it covers every earlier block, not only the last one. Several blocks may also start at the same spot. Once one of them is met, the furthest end lies past that start, so the same place is never counted twice.

### Cost

Sorting takes O(m log m) time, and each walk takes O(m). The total is O(m log m), done at most twice. The sorted copy takes O(m) space. The size of the board, n, doesn't matter.
