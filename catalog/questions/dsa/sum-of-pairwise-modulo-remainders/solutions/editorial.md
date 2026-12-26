## Check every ordered pair

Each pair takes two small divisions. The trouble is how many pairs there are.

Put the pairs in a grid, with `i` for the row and `j` for the column. The simplest way adds up every cell. The picture below runs it for `n = 5`, one row at a time.

<figure data-figure="every-pair"></figure>

It is correct, because no cell is skipped. But the largest `n` is 200,000, which makes 40 billion cells. That is O(n²) time, far too slow. Only a total is kept, so it is O(1) space.

## Add up each row at once

A lot of that work can be skipped. Look at what the grid holds, in the picture below.

<figure data-figure="halves"></figure>

So three facts shrink the task:

- When `i = j`, the pair adds 0.
- Each pair above the diagonal has a twin below it. Add up one half, then double it.
- When `j` is larger than `i`, `i mod j` is just `i`. Row `i` has `n - i` such cells, so they give `i × (n - i)` together.

What is left is `j mod i`. As `j` grows, these remainders count from 0 to `i - 1`, then start again. That is the insight: a repeating row can be added up with a formula, without visiting its cells.

The picture below takes one longer row. Call each run of 0 to `i - 1` a block, and watch where the last one stops.

<figure data-figure="one-row"></figure>

Let `q = n // i` and `r = n mod i`. Then row `i` has two parts:

- **Full blocks.** Each adds up to `i × (i - 1) / 2`. There are `q` of them counting from `j = 0`. The first one has `j` below `i`, so `q - 1` count.
- **The leftover.** After the last full block come the remainders 0 to `r`. They add up to `r × (r + 1) / 2`.

The picture below does this for every row of `n = 5`. Each row takes one step, however long it is.

<figure data-figure="row-sums"></figure>

### Why nothing is missed

The full blocks and the leftover meet with no gap, and together they cover every `j` from `i` to `n`. The value `j = i` is included, but its remainder is 0, so it changes nothing. Every pair with `i` below `j` is therefore counted once, and doubling counts its twin. For `n = 1` the only pair adds 0, and the formula gives 0.

The usual slip is to add the full blocks and forget the leftover. The last picture shows it on `n = 5`. That code returns 42, but the answer is 52.

<figure data-figure="dropped-leftover"></figure>

Two smaller slips also cost the answer:

- **Counting `q` full blocks, not `q - 1`.** For `n = 2` that gives 4, but the answer is 2.
- **Using 32-bit integers.** For the largest `n`, `i × (n - i)` reaches 10 billion. C++ and Java need 64-bit integers before the modulo.

### Cost

Each row takes a fixed amount of arithmetic, and there are `n` rows. That is O(n) time: 200,000 steps, not 40 billion. Only a few numbers are kept, so it is O(1) space.
