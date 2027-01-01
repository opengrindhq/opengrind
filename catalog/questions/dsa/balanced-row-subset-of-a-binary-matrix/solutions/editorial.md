## Try every set of rows

A balanced set can have any size, and nothing in the question says which rows to start from.

The plainest way is to try them all. For each set of rows, count the ones in every column. Then compare the fullest column with half the size of the set, rounded down.

The picture below walks an example with three rows. Watch the counts under the grid, and the boxes of sets crossed out one by one.

<figure data-figure="every-subset"></figure>

It is correct, because no set is skipped. But `m` rows make `2^m` sets, and checking one reads up to `m` rows of `n` cells. That is O(2^m × m × n) time and O(m) space for the chosen rows. Thirty rows already make a billion sets, and the grid can have 10,000.

## Mask each row and look for an all-zero row or a disjoint pair

Start with the smallest sets, because they are the easiest to check.

**One row.** Half of one rounds down to zero, so the row may hold no ones. A row of zeros is an answer by itself.

<figure data-figure="zero-row"></figure>

**Two rows.** Half of two is one, so each column may hold a single one. The two rows must never have a one in the same column.

Now the surprise: with at most five columns, we never need a larger set.

### Why larger sets add nothing

Suppose there is no row of zeros, and every two rows share a column with a one. Take any set of `k` rows. We will show it can't be balanced.

If it were, each column would hold at most `k / 2` ones. Five columns would hold at most `2.5 × k`, so some row in the set has only one or two ones. Look at the row with the fewest.

- **It has a single one.** Every other row shares that column with it. So the column holds `k` ones, which is too many.
- **It has two ones.** Every other row has a one in at least one of those two columns. That gives `k - 1` ones, plus two from the row itself: `k + 1` in all. Two columns may hold only `k` between them.

Either way the set fails. The picture below shows the second case.

<figure data-figure="fewest-ones"></figure>

So if no single row and no pair works, the answer is an empty list.

### Comparing rows quickly

Testing every pair of 10,000 rows is still about 50 million tests. But with five columns there are only 32 different rows, so most are repeats.

Give column `j` the worth `2^j`, and add up the worths where a row has a one. This number is called a bitmask. Equal rows get equal numbers, so we keep only the first row for each.

<figure data-figure="row-numbers"></figure>

Then test the pairs of kept rows. The bitwise AND of two masks keeps exactly the ones they share. When it is 0, the pair is balanced. The picture below continues the same example and stops at the first pair that works.

<figure data-figure="pair-check"></figure>

The two rows don't have to be exact opposites. On `two-by-five-sparse`, three columns are zero in both rows, and the pair is still balanced.

### Cost

Reading the grid takes O(m × n) time. After that there are at most 31 kept rows, so at most 465 pairs, however long the grid is. The kept rows take O(1) space for the same reason.
