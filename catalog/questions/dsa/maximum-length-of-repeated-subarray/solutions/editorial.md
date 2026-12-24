## Extend from every pair of starts

The shared run can sit at a different place in each array, so we don't know how to line the arrays up.

The plain way is to try every line-up. Pick a start `i` in `nums1` and a start `j` in `nums2`. Then walk right in both arrays for as long as the values match. The number of values matched is `k`. Keep the largest `k` over all pairs of starts.

The picture below runs this on `[7, 4, 9]` and `[7, 4, 6, 9]`. Watch the step where both starts are 4. It compares values that an earlier scan already compared.

<figure data-figure="every-start"></figure>

This is correct, because every shared run starts at some pair. But the scans repeat each other. On two arrays of 1,000 equal values, they compare over 300 million pairs.

With lengths `n` and `m`, there are `n × m` pairs of starts, and a scan is at most as long as the shorter array. The time is O(n · m · min(n, m)). The space is O(1).

## Table of run lengths, one row at a time

Look at where a shared run ends, not where it starts. Take one value from each array and call them `a` and `b`. How long is the longest shared run that ends exactly at this pair?

- If `a` and `b` are the same, the run goes on from the one that ends one position earlier in both arrays. Its length is that length plus one.
- If they differ, no shared run can end here. The length is 0.

So each scan becomes one addition, once the earlier length is known. Keep the lengths in a table, with a row for each value of `nums1` and a column for each value of `nums2`. One position earlier in both arrays is one row up and one column left. An extra row and column of 0 stand for "no value before". Filling a table from smaller answers like this is called dynamic programming.

The picture below fills the table for the same two arrays. At each match, watch the arrow from the blue cell, the run being made longer. Then watch the cell where 9 meets 6: the run 7, 4 stops there.

<figure data-figure="run-table"></figure>

The answer is the largest cell in the table. It is often not the last one.

### Why nothing is missed

Every shared run ends at some pair of values, and every pair has a cell. The cell holds the longest run that ends there, because a run can only grow from the pair just before. So the largest cell is the longest shared subarray.

### The traps

A mismatch must reset the cell to 0. If the cell copies the earlier length instead, a broken run carries on. On `[1, 0, 1]` and `[1, 1, 1]` that finds 2, joining the two 1s of the first array across the 0. The answer is 1.

A subarray can't skip values. If a cell takes the larger of the cells above and to its left when the values differ, the code finds the longest common subsequence, a different question. On `[1, 2, 3]` and `[1, 3, 2, 3]` that gives 3. The answer is 2, for `[2, 3]`.

### Keep only two rows

A cell reads one cell, in the row above. So two rows are enough: `prev`, the row above, and `cur`, the row being filled. The largest number goes in `best`, because its row may be thrown away.

The picture below fills the same table a whole row at a time. Nothing reads the crossed-out rows again.

<figure data-figure="two-rows"></figure>

### The cost

There are `n × m` cells, and each takes constant work, so the time is O(n · m). Two rows of `m + 1` numbers make the space O(m).
