## Try every run

Checking whether a run is good is easy: look at its two ends. But the sum depends on everything between them, and the values can be negative. So a longer run is not always better.

The simplest way is to try every run. Fix a start, then take in one value at a time and keep the sum. Each time the two ends are `k` apart, compare the sum with the best so far.

The picture below runs this on the second example, `nums = [-5, 1, 1, -5]` with `k = 6`. The grid has a cell for every run: the row is its start, the column its end. A good run turns green.

<figure data-figure="every-run"></figure>

It is correct, because no run is skipped. But 100,000 values make about 5 billion runs. That is O(n²) time and O(1) space, which is too slow. Most of that work adds up the same values again.

## One pass with a running total

Keep one running total from the front of the list. In `[-5, 1, 1, -5]` it goes -5, -4, -3, -8.

A run's sum is the running total at its end minus the running total just before its start. This is called a prefix sum.

Now fix an end. The first part is the same for every run that ends there. So the largest sum comes from the start with the lowest running total before it.

A good run ending at `x` can only start with `x - k` or `x + k`. So for each value, one number is enough: the lowest running total just before a start with that value. We keep these in a table. For each value `x`:

1. Look up `x - k` and `x + k` in the table.
2. For each one found, the sum is the running total here minus the stored one. Keep the largest.
3. Store the running total from just before `x`, if `x` is new or this one is lower.

The picture below runs this on the same list. Each row of the grid now gives a start value, with an arrow to the running total before it. Watch the last step: two good runs end there, and the table points at the better one.

<figure data-figure="lowest-before"></figure>

The table is a hash map.

### Why nothing is missed

Every good run has an end. When we reach it, its start is already in the table, or another start with the same value and a sum at least as large. Looking up both `x - k` and `x + k` covers a smaller start and a larger one. The best over all ends is the answer.

### Why not the first start

It is tempting to store each value once and never change it. The picture below does that on `nums = [2, -10, 2, 3]` with `k = 1`.

<figure data-figure="first-start"></figure>

The -10 pulls the running total down, so the second 2 is the better start. Always keeping the latest start fails too. On `[5, 1, 5, 1, 5, 1]` with `k = 4`, it returns 6, but the answer is 18.

### Two slips at the end

Don't start the best sum at 0. On `[-2, -9, -4, -7]` with `k = 5` the answer is -13, and 0 would hide it. Return 0 only when no good run was found.

The sums also need 64 bits: 100,000 values of a billion pass what 32 bits can hold.

### Cost

Each value costs two lookups and at most one store, which take constant time on average. So this is O(n) time. The table can hold every different value, so it is O(n) space.
