## Sort each block

Two choices are tangled here: which blocks to level, and what value to bring each one to. Blocks never share a position, so no move helps two of them. That lets us settle the value first, one block at a time.

Say we bring a block to some level. Each number then costs its distance to that level. The cheapest level is the median, the middle number once the block is sorted.

Here is why. At the median, raising the level by 1 gets closer to the numbers above it. But at least half the numbers are at the median or below, and each of those gets 1 further away. So the total can't fall. Lowering the level fails the same way. With an even `x`, any level between the two middle numbers costs the same, and we take the lower one.

The picture below prices every block of the first example. Watch the shaded level against the tops of the columns.

<figure data-figure="level-each-block"></figure>

The average looks just as natural, and it is wrong. One far number drags it away from all the others. Here it is right four times and then fails.

<figure data-figure="average-trap"></figure>

The test `one-spike` shows the same mistake at a larger scale: it gives 1,333,332 instead of 999,999.

### Choose the blocks

Now every block has a price. Taking the cheapest one first doesn't work. In the first example the cheapest block starts at position 2, and no second block fits beside it.

So look at the last number instead. Either no chosen block ends there, or one does. If one does, the others must all fit in front of it. That gives two choices for each count of blocks and each number of positions used:

- **Leave the last number out:** the same count of blocks, with one number fewer.
- **End a block there:** its cost, plus the best for one block fewer in the numbers before it.

Keep the smaller. Storing these answers and building on them is called dynamic programming.

In the picture, the orange box is the first choice. The blue box is what the second one builds on.

<figure data-figure="choose-blocks"></figure>

The blue box is always `x` columns back. That is what keeps blocks apart. Look back fewer columns and two blocks can share a position: one column too few gives 7 on `cheapest-in-the-middle`, where the answer is 9.

### Cost

There are about `n` blocks, and sorting each takes O(x log x) time. That is O(n · x · log x). The table adds O(n · k), with `k` at most 15. With 100,000 numbers and blocks of 50,000, the sorting is far too slow. The costs and two rows of the table take O(n) space.

## Track each block's median with two heaps

From one block to the next, one number leaves and one joins. Yet we sort each block from nothing. We only need two things from a block: its median, and the total distance to it.

Cut the sorted block at its middle. The smaller half goes in `low`, a heap with its largest number on top. The larger half goes in `high`, a heap with its smallest on top. If `low` holds half the numbers, rounded up, its top is the median.

The distances don't need a loop either. Every number in `low` must rise to the median, and every number in `high` must come down to it. So a count and a sum for each half are enough:

- raising `low` takes `median × count − sum`
- lowering `high` takes `sum − median × count`

When the block slides, one number joins and one leaves. If `low` then holds one too many or one too few, a top crosses to the other half.

The number that leaves may be deep in a heap, out of reach. So take it out of the count and the sum now, and leave the entry where it is. It is thrown away when it reaches the top. This is called lazy deletion. The picture shows those numbers in grey. Watch the 6.

<figure data-figure="two-halves"></figure>

The costs are 5, 3, 2, 6 and 6, the same as from sorting. The blocks are then chosen with the same table.

### Why it's correct

A new number joins `high` only when it is above `high`'s smallest number. Only tops cross. So nothing in `low` is ever above anything in `high`, and the cut stays at the middle.

Every top is checked before it is used, so a number that has left is never read. Skip that check and `repeated-pairs` returns 14 instead of 0.

### Cost

Each number joins once and is thrown away at most once. At most one crosses per slide. Heap steps take O(log n), so all the costs take O(n log n) time. The table adds O(k · n). The heaps, the costs and two table rows take O(n) space.

In C++ and Java, use 64-bit integers for the sums and the total. The answer to `big-windows` is over 7 billion.
