## Try every rectangle

The numbers can be negative, so a bigger rectangle can have a smaller total. When a total goes above `k`, we can't stop: one more column may bring it back under.

The simplest way is to try them all. A rectangle has a top row, a bottom row, a left column and a right column. For each choice of the four, add up the cells. Keep the largest total that is at most `k`.

The picture below runs this on `[[2, -1], [-3, 4]]` with `k = 3`. The grid on the right has a cell for every rectangle. Its labels say which rows and which columns the rectangle covers.

<figure data-figure="every-rectangle"></figure>

It is correct, because no rectangle is skipped. But a grid of `m` rows and `n` columns has about `m²n²/4` of them. For 100 by 100 that is about 25 million, and a large one has thousands of cells to add. This is O(m³n³) time and O(1) space. We need a way to settle many rectangles at once.

## Fix two rows, then search the columns with sorted totals

Fix only the top and bottom rows. Every rectangle with those two edges uses whole columns between them. So add up each column into one number, and the rows become a single line.

The picture below does this for `[[-2, 4, -1], [5, 4, -1]]`. When the bottom row moves down, one more row is added to the line.

<figure data-figure="one-line"></figure>

A rectangle is now a run of neighbours in that line. Walk along the line with a running total. A run's total is the running total at its end minus the running total just before it starts.

So at each column, we choose which earlier total to take away. Two things decide it:

- It must be at least `running - k`. A smaller one leaves more than `k`.
- Among those, it should be the smallest. Taking away less leaves more.

Keep the earlier totals in sorted order. Then the one we want is the first that is at least `running - k`, and a binary search finds it.

The picture below runs this on the same grid with `k = 7`. Watch the last column of rows 0–1. Total 0 is too small, 3 is the first that is large enough, and 11 never needs a look.

<figure data-figure="one-lookup"></figure>

Running totals like these are called prefix sums. A collection that stays in order as you add to it is a sorted set.

### Why nothing is missed

Every rectangle has one top row, one bottom row and one right column. We visit each such choice once. By then, the total before every possible left column is in the sorted totals. The lookup rejects only totals that break the limit, or that give a smaller rectangle.

Three details matter:

- **The sorted totals start with 0.** It stands for the start of the line, before any column. Without it, the grid `[[5]]` with `k = 5` has no answer.
- **The largest run isn't enough.** On `[[4, 4]]` with `k = 5`, the largest run is 8, which is too big. A single 4 still fits.
- **Each pair of rows starts again.** Totals from another line belong to other rectangles.

### Cost

There are about `m²/2` pairs of rows, and each walks the `n` columns. A lookup and an insert in a balanced tree take O(log n), so this is O(m² · n log n) time. The line and the sorted totals hold about `n` numbers each, so it is O(n) space.

C++ and Java have such a tree built in. The Python and JavaScript code keeps a sorted list. The lookup is still O(log n), but an insert may shift up to `n` numbers. With at most 100 columns that shift is tiny.

If the grid has many more rows than columns, fix two columns instead. The squared side is then the shorter one.
