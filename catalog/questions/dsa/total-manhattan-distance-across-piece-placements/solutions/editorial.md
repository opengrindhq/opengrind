## Measure every placement

One placement is easy to measure. The hard part is how many there are.

Still, start there. List every way to choose `k` cells, add the distances of its pairs, and keep one total.

The picture below does this on a small grid, where four placements are enough. Each step fills one row. When it ends, read down the columns.

<figure data-figure="placements"></figure>

This is correct, because no placement is skipped. But 30 pieces on a 7 by 9 grid already have about 9 × 10^17 placements. The time is O(C(m × n, k) × k²), where C(a, b) is the number of ways to choose b things from a. The space is O(k).

## Count the pairs at each gap

In that picture, every column had the same number of filled boxes. That always holds.

**Put two pieces on any pair of cells. The other `k - 2` pieces go on the other `m × n - 2` cells, so every pair sits in C(m × n - 2, k - 2) placements.** Which pair it was makes no difference.

So measure each pair of cells once, add those distances, and multiply by that count. Adding up each part of a sum this way is often called the contribution technique.

There can still be 5 billion pairs of cells. But a distance is rows plus columns, so we can add all the rows first and all the columns after. Two rows that are `gap` apart stay `gap` apart whichever columns the cells are in. One product then counts all the pairs at that gap.

The picture below runs this on the first example. Watch the blue and orange cells: any blue one pairs with any orange one.

<figure data-figure="gaps"></figure>

### Dividing under a modulus

C(a, b) is a fraction, and a remainder can't be divided in the usual way. Multiply by the modular inverse of the bottom instead. As `10^9 + 7` is prime, that inverse is `bottom` to the power `10^9 + 5`.

### Cost

There is one step for each gap and one for each extra piece. That is O(m + n + k) time and O(1) space.

## Total pair distance times a binomial coefficient

The loops over gaps can go too. Take one line of `n` cells. How much do the distances between all its pairs add to?

A line of `n` cells has `n + 1` walls, counting both ends. The picture below draws each pair once for every wall between its cells. Its last step goes from the line back to the whole grid.

<figure data-figure="walls"></figure>

So the distances in a line add to the number of ways to choose 3 walls from `n + 1`. That is `(n + 1) × n × (n - 1) / 6`, or `n × (n² - 1) / 6`.

Each end can be in any of `m` rows, so the columns add `m² × n × (n² - 1) / 6`. The rows add `n² × m × (m² - 1) / 6`. In the first example these are 16 and 9, the same 25 as before.

The code first adds each pair in both orders, so it divides by 3 where these divide by 6. It halves that sum, then multiplies by C(m × n - 2, k - 2), as before.

### Why nothing is missed

Every pair of cells is counted once for its rows and once for its columns. Every placement that holds the pair is counted by the last factor. So each distance is added exactly as often as brute force adds it.

### Close misses

- **Mixing up the sides.** The columns' sum is multiplied by `m²`, not `n²`. On `two-by-three-pair` the mix-up returns 45 instead of 25.
- **Forgetting to halve.** Counting both orders of a pair doubles the answer: 2 instead of 1 on `one-by-two`.
- **Dividing remainders.** Using `//` on the two remainders passes the small tests and fails on `seven-by-nine`.
- **32-bit sums.** The distances alone can add to about 1.7 × 10^14, so use 64-bit integers in C++ and Java.

### Cost

The two sums take constant time, and the binomial coefficient takes `k - 2` steps. That is O(k) time and O(1) space.
