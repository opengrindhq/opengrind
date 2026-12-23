## Try every pair of starts

A shared piece can sit at a different place in each string, so we don't know how to line the strings up.

The plain way is to try every line-up. Pick a start `i` in `str1` and a start `j` in `str2`. Then walk right in both strings for as long as the letters match. The number of letters matched is `k`. Keep the largest `k` over all pairs of starts.

The picture below runs this on `cat` and `cart`. Watch the step where both starts are `a`: it compares letters that an earlier scan already compared.

<figure data-figure="every-start"></figure>

This is correct, because every shared piece starts at some pair. But the scans repeat each other. On two strings of 2,000 letters `a`, most scans run for hundreds of letters.

With lengths `n` and `m`, there are `n × m` pairs of starts, and a scan is at most as long as the shorter string. The time is O(n · m · min(n, m)). The space is O(1).

## Table of shared runs

Look at where a shared run ends, not where it starts. Take one letter from each string and call them `a` and `b`. How long is the longest shared run that ends exactly at this pair?

- If `a` and `b` are the same, the run goes on from the one that ends one letter earlier in both strings. Its length is that length plus one.
- If they differ, no shared run can end here. The length is 0.

So each scan's work is one addition, once the earlier length is known. Keep the lengths in a table, with a row for each letter of `str1` and a column for each letter of `str2`. One letter earlier in both strings is one row up and one column left. An extra row and column of 0 stand for "no letter before". Filling a table from smaller answers like this is called dynamic programming.

The picture below fills the table for `cat` and `cart`. Watch the blue cell at each match: it is the run being made longer. Then watch the cell where `t` meets `r`: the run `ca` stops there.

<figure data-figure="run-table"></figure>

The answer is the largest cell in the table. It is often not the last one.

### Why nothing is missed

Every shared piece ends at some pair of letters, and every pair has a cell. The cell holds the longest run that ends there, because a run can only grow from the pair just before. So the largest cell is the longest shared piece.

### The traps

A substring can't skip letters. If a cell takes the larger of the cells above and to its left when the letters differ, the code finds the longest common subsequence, a different question. On `abxcd` and `acdxy` that gives 3, for `acd`. The answer is 2, for `cd`.

Comparing only letters at the same position misses pieces that are shifted. On `xabc` and `abcy` it finds 0, but `abc` is in both.

### Keep only two rows

A cell reads one cell, in the row above. So two rows are enough: `prev`, the row above, and `cur`, the row being filled. The largest number goes in `best`, because its row may be thrown away.

The picture below fills the same table a whole row at a time. Nothing reads the crossed-out rows again.

<figure data-figure="two-rows"></figure>

### The cost

There are `n × m` cells, and each takes constant work, so the time is O(n · m). Two rows of `m + 1` numbers make the space O(m).
