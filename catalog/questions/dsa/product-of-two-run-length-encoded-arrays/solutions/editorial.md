## Expand, multiply, encode

Multiplying two lists entry by entry is easy. Here the entries are hidden inside blocks, and the blocks of `a` and `b` don't end in the same places.

The simplest way is to undo the blocks. Unroll both lists, multiply them position by position, and build the answer's blocks as the products come. If a product equals the value of the answer's last block, add 1 to that block's count. Otherwise begin a new block.

The picture below runs this on the fourth example. Each step works out one column.

<figure data-figure="every-entry"></figure>

It is correct, but look at the repeats. `6 × 2` is worked out three times in a row, for the same result each time.

Those repeats are the whole cost. The input may have only 100,000 blocks, yet they can stand for a billion entries. Time and space both grow with the unrolled length, so this is far too slow.

## Walk both run lists together

A block is also called a run, and lists written this way are run-length encoded. We want to work on whole blocks and never unroll them.

The product can only change where a block of `a` or a block of `b` ends. **Between two such places both values stay the same, so one multiplication covers every entry there.** Call that part a stretch. The picture below colours the five stretches of the fourth example.

<figure data-figure="stretches"></figure>

So how long is the next stretch? It starts where the last one stopped, and it ends when either current block runs out. That is the smaller of the two counts still left.

This needs little to remember. Index `i` is the current block of `a`, and `ra` is how many of its entries are left. Index `j` and `rb` do the same for `b`. Each step does three things:

1. Take `min(ra, rb)` entries.
2. Multiply the two values once. If the answer's last block already holds that product, add the count to it. Otherwise begin a new block.
3. Subtract the count from both sides. A side that reaches 0 moves to its next block.

In the picture below, watch the rows in the middle. The green cells are the entries both blocks still have. The shorter row is used up, and the longer one keeps the rest for the next step. If they are equal, both are used up.

<figure data-figure="walk"></figure>

Unrolling took ten multiplications. This takes five. Moving one index through each list like this is called two pointers.

### Why nothing is missed

Each step takes the same number of entries from both lists, so the two sides always stand at the same position. Nothing is skipped or multiplied with the wrong partner. The unrolled lengths are equal, so both lists run out in the same step.

### Two traps

**Adding every stretch as its own block.** In the third step above, `6 × 2` gives 12, and `3 × 4` had just given 12 too. The values changed but the product didn't. Without a look at the answer's last block, we would return `[12, 2], [12, 3]` in place of `[12, 5]`.

**Moving both indexes every time.** With `a = [[1, 3]]` and `b = [[2, 1], [3, 1], [4, 1]]`, the single block of `a` must meet all three blocks of `b`. Moving both after one step returns only `[[2, 1]]`. Move only a side that has nothing left.

### Cost

Let `n` and `m` be the number of blocks in `a` and `b`. Every step uses up at least one block, so there are fewer than `n + m` steps, each with constant work. That is O(n + m) time, however large the counts are.

Each step adds at most one block, so the answer takes O(n + m) space. Beyond it we keep only two indexes and two counts.
