## Fill each block

Every number in `c` is easy: it is one entry of `a` times one value of `b`. The hard part is knowing where each product goes.

Start with the size. `c` has `n × p × m × q` cells, and each one needs its own number. So no method can do less work than that. The plain way, one multiplication per cell, is already the best there is. What is left is to get the places right.

One way is to go through the cells of `c` and ask which entry and which value each one needs. That works, but it takes a division and a remainder for the row, and the same again for the column. It is simpler to go through `a` and fill one whole block at a time.

Take the entry `a[i][j]`. There are `i` blocks above its block, and each is `p` rows tall. There are `j` blocks to its left, and each is `q` columns wide. So **its block starts at row `i × p` and column `j × q`**. The code calls these `top` and `left`.

Inside the block, nothing moves around. The value `b[k][l]` is `k` rows down and `l` columns across in `b`, so its product is `k` down and `l` across in the block:

`c[top + k][left + l] = a[i][j] × b[k][l]`

The picture below runs this on the first example, one block per step. Watch `top` go up by 3, the height of `b`, while `left` goes up by 2, its width.

<figure data-figure="blocks"></figure>

### Why it's correct

Each block starts exactly where the one before it ends, both down and across. So no two blocks overlap, and no gap is left between them. Every cell of `c` is written once, with the right product.

Zeros and negative numbers need no special care. An entry of 0 still gets its block, full of zeros. In the third example that block is the whole answer.

### The trap

It is easy to use the same size in both directions, and write `j × p` for `left`. When `b` is square, `p` and `q` are equal and the slip doesn't show. The test `non-square-trap` has a `b` with two rows and one column. Watch where the second block lands in the picture below.

<figure data-figure="across-by-rows"></figure>

When `b` is wider than it is tall, the same slip moves each block too little. Then a block overwrites part of the one before it. The test `column-first` has a wide `b` but still passes, because `a` has one column and `j` is always 0.

The other slip is to swap `a` and `b`. The blocks then follow the entries of `b`, and the numbers come out in a different order. The first example catches it.

### Cost

Each cell of `c` takes one multiplication, so the time is O(n × m × p × q). At the largest sizes that is 20 × 20 × 20 × 20 = 160,000 cells. The space is the same, and all of it is the answer itself. Beyond that, the code keeps only a few whole numbers.
