## Check every earlier cut point

Whatever moves we make, the final array is the original one cut into blocks, each block summed. So the question is where to cut. The hard part is that a cut that looks good now can leave small numbers for later, and they must be merged to keep up.

Work through the array one prefix at a time. A prefix is the first `i` numbers, and "cut `i`" is the place right after them. For each prefix, keep two things:

- the most blocks it can form
- its last block, as small as possible for that many blocks

The last block starts at some earlier cut `j`. Its sum is the running total at `i` minus the running total at `j`. The cut fits if that sum is at least `j`'s own last block. Among the cuts that fit, take the most blocks, then the smallest last block.

The picture below runs this on the fourth example. In the grid, each step adds a row: one cell for each cut tried.

<figure data-figure="every-cut"></figure>

There are `n` prefixes and up to `n` cuts for each, so this is O(n²) time and O(n) space. For 100,000 numbers, that is about 5 billion cuts to try.

## Keep a monotone queue of cut points

Look at the green cells in the last picture. Each one is the latest cut that fits. That always holds:

- **A smaller last block.** The later the block starts, the fewer numbers are in it.
- **No fewer blocks.** Adding a number to the last block never breaks the order. So a longer prefix can form at least as many blocks as a shorter one.

So the most blocks and the smallest last block come together, from the same cut. We only need to find the latest cut that fits.

When does cut `j` start to fit? Once the running total reaches its own total plus its last block. Call that its ready total. It is known as soon as `j` is worked out, and it never changes.

In the picture below, each column is a cut's ready total, and the shaded level is the running total. Watch the green column: it is always the furthest right of those under the level.

<figure data-figure="ready"></figure>

Two kinds of cut can now be thrown away for good:

- **Passed.** A later cut is ready too. The total only grows, so the later one stays ready and stays better.
- **Beaten.** A newer cut is ready at the same total or sooner. Any total that is enough for the old cut is enough for the newer one.

The cuts left have ready totals that rise from front to back. That makes a monotonic queue: a queue whose values stay in order because we drop what breaks it. Passed cuts leave at the front, and beaten cuts leave at the back. The front is then the cut to use.

<figure data-figure="queue"></figure>

### The traps

Cutting as soon as a block is large enough looks right, but fails on `[2, 1, 3, 3]`. It makes 2, then 1 + 3 = 4, and the last 3 is too small to stand alone. That is 2 blocks. Merging 2 and 1 first gives `[3, 3, 3]`.

Skipping the drop at the back fails too. On `[3, 2, 1, 3, 2, 1, 4]`, a beaten cut blocks a ready one behind it. The count comes out as 4, and the answer is 5.

### Cost

Each cut joins the queue once and leaves at most once. So all the drops together take O(n) time, and so does the whole pass. The totals, blocks, last blocks and queue take O(n) space.

A ready total can reach 2 × 100,000 × 100,000, or 20 billion. Use 64-bit integers for the sums in C++ and Java.
