## Try every last multiplication

The order of the matrices is fixed, but the grouping isn't, and the grouping decides the cost. On the first example, `[10, 20, 5, 30]`, one grouping costs 2500 and the other costs 9000. We can't tell which join should come first.

So look at the end. Whatever the grouping, one multiplication comes last. It joins a left block, already made into one matrix, with a right block made into one. A block is a run of neighbouring matrices.

We don't know where that last join falls, so try every place. Solve the left block and the right block in the same way, then add the cost of the join. Keep the smallest total. A block of one matrix costs 0.

The picture below does this for the third example, `[3, 4, 5, 6]`. Each box is a block. At the last step, look for boxes that ask for the same block again.

<figure data-figure="every-split"></figure>

It is correct, because every grouping has some last join. But the repeats grow fast. Each extra matrix triples the number of boxes, so `n` matrices take O(3ⁿ) time. The calls go at most `n` deep, which is O(n) space.

## Cheapest cost for every block

There are not many different blocks. A block is only a first matrix and a last one, so `n` matrices have about `n²/2` of them. Solve each block once and write its cost down.

What does the last join cost? A block joined into one matrix keeps only its first and last size. The picture below shows this on the fourth example, `[4, 5, 2, 3, 6]`.

<figure data-figure="last-join"></figure>

So the last join multiplies three sizes: the first, the shared one, and the last. How each side was grouped inside doesn't change that. This is why each side can be solved on its own, at its cheapest.

Both sides of a block are shorter than the block. So fill a table from short blocks to long ones. The picture below fills it for the same example. Watch the blue and orange cells: they are always filled before they are read. The top right cell is the whole chain.

<figure data-figure="blocks"></figure>

Filling a table of blocks from short to long is called interval dynamic programming.

### Why not take the cheapest join first?

It is tempting to make the cheapest join each time. The picture below tries it on the same sizes.

<figure data-figure="cheapest-now"></figure>

A join uses up the size it shares. The cheapest join often uses up a small size that later joins needed. `[5, 2, 10, 11]` fails the same way: this rule gives 650, and the answer is 330.

### Watch the sizes

With `n` matrices there are `n + 1` sizes. Matrix `j` ends at `dims[j + 1]`, not `dims[j]`. So the join of block `i` to `j` after matrix `k` costs `dims[i] × dims[k + 1] × dims[j + 1]`.

### Cost

There are about `n²/2` blocks, and each tries fewer than `n` places for its last join. That is O(n³) time, about 160,000 tries for 99 matrices. The table takes O(n²) space.
