## Count each square size

Squares of different sizes overlap, so counting them by eye goes wrong fast. We need an order that meets every square exactly once.

A square is fixed by two things: its size and its top-left cell. So take one size at a time, and ask where its top-left cell can be.

A square of size `k` covers `k` rows. It can start in row 1, row 2 and so on, but its last row must still be in the grid. That leaves `N - k + 1` rows to start in. In the same way there are `M - k + 1` columns. Any of those rows goes with any of those columns, so size `k` gives `(N - k + 1) × (M - k + 1)` squares.

The picture below does this for the first example. Watch the green cells shrink as the square grows.

<figure data-figure="one-size"></figure>

Stop at the smaller side, because a bigger square doesn't fit. Running to the larger side breaks the sum. In a grid of 2 rows and 4 columns (`wrong-bound-trap`), size 4 would have `2 - 4 + 1 = -1` rows. That adds -1, and the result is 10 where the answer is 11.

This takes `min(N, M)` steps for each grid, and O(1) space beside the answers. One grid can need a billion steps, and there can be 100,000 grids. That is far too slow.

## Sum in closed form

The counts follow a pattern. Size `k` can't start in the last `k - 1` rows or the last `k - 1` columns. So instead of visiting every size, we can add up what all the sizes lose.

Let `s` be the smaller side. The sizes 1 to `s` lose 0, 1, 2, up to `s - 1` rows, and as many columns. The total then has three parts:

1. **Whole grids.** If every size could start in every cell, there would be `s × N × M` places.
2. **Lost rows and columns.** A lost row has `M` cells and a lost column has `N`. Take away `(N + M) × (0 + 1 + … + (s - 1))`.
3. **Corners.** Where a lost row crosses a lost column, a cell was taken away twice. Add back `0² + 1² + … + (s - 1)²`.

The picture below shows the three parts for the first example, with one copy of the grid for each size.

<figure data-figure="whole-sum"></figure>

Both sums have a known formula, called a closed form, which needs no loop:

- `0 + 1 + … + (s - 1) = s(s - 1) / 2`
- `0² + 1² + … + (s - 1)² = (s - 1)s(2s - 1) / 6`

The first pairs the smallest number with the largest: every pair adds to `s - 1`. To check the second, raise `s` by one. The formula grows by exactly `s²`, which is the next term, and it starts at 0 for `s = 1`.

### Why it's correct

The sizes run from 1 to `s`, so no size loses more rows or columns than the grid has. Each cell a size can't start in ends up taken away once. A corner cell is taken twice, by its row and its column, then added back once. What is left is the count from the first approach.

### Keep the numbers in range

With both sides at a billion, the sum is near `3 × 10^26`. That is too big for 64 bits. In C++ and Java, take the modulo after each product.

Two steps then need care. Dividing by 6 after a modulo gives a wrong number, so multiply by `166666668` instead. It undoes a multiplication by 6 under this modulo, because `6 × 166666668` leaves remainder 1. And a subtraction can go below zero, so add the modulo before the last remainder. The test `max-square` catches the first mistake, and `random-sizes` the second.

Python and JavaScript's `BigInt` hold the full value, so one modulo at the end is enough.

### Cost

Each grid takes the same few sums whatever its size. That is O(1) time per grid, and O(1) space beside the answers.
