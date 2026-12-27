## Rank equal values together, one value at a time

Most cells never meet, yet a rank can depend on a cell far away. A cell must beat the smaller cells in its row and column. Those had to beat the ones in their own lines, and so on.

A simple way is to give every cell rank 1, then sweep the grid. Raise any cell that breaks a rule, and repeat until nothing changes. It works, but one long chain of growing values can need a sweep for each link. With 500 rows and 500 columns, that is far too slow.

### Smallest value first

The sweeps repeat because we rank a cell before the cells it depends on. So take the cells from the smallest value to the largest. When we reach a cell, every smaller value in its row and column already has its final rank.

We don't need to look at those cells again. **Beating the largest rank in the row and in the column beats them all.** So keep two lists: the largest rank given so far in each row, and in each column. The new rank is the bigger of the two, plus 1.

The picture below runs this on `late-tie`, a small grid that holds 30 twice in one column. The extra column and row, marked max, are those two lists. Watch the two 30s.

<figure data-figure="one-by-one"></figure>

### Where ties break it

The first three ranks follow the rule. But the top 30 took rank 2 before we saw that the bottom 30 must beat a 2. Equal cells in one line have to be ranked together.

A tie can also reach further than one line. In the first example, the top-left 5 and the bottom 5 share no row and no column. But the top-right 5 shares a line with each of them. All three must match.

To find who must match, make each row and each column a node. An equal cell lies on one row and one column, so it links those two. The picture below draws that for the 5s.

<figure data-figure="links"></figure>

Equal cells in the same group must share a rank. Equal cells in different groups have no rule between them.

### Group by group

For each value, from the smallest:

1. Join the row and the column of every cell with that value.
2. For each group, find the largest rank kept for any of its rows and columns.
3. Give every cell in the group that rank plus 1, and write it back to its row and column.
4. Undo the joins, so the next value starts fresh.

Joining two groups and finding a node's group must be fast. That is what union-find does. Each node points to a parent, and following parents leads to one root that names the group.

The picture below runs the first example. Watch the 5s: the top-right one has only a 1 to beat in its own row and column. It still takes 3, because the bottom 5 must beat a 2.

<figure data-figure="by-value"></figure>

### Why it's correct

A group has to beat every smaller value in its rows and columns. The largest kept rank belongs to one of them, so no lower rank is allowed. One more than it beats them all, so it is the smallest rank that works. Larger values come later and always land above it.

### Near misses

- **Giving all equal values one rank** fails on `example-1`, the grid with rows 3, 1, 2 and 1, 3, 9. The lower 3 gets rank 3, but it has only 1s to beat, so it should be 2.
- **Keeping the joins for the next value** gives the 9 in `example-1` rank 4, not 3. Its row is still joined to the lines of the 1s, and those have a higher rank in them.
- **Matching a cell only with its direct neighbours in the tie** gives the top-left 5 in `linked-ties` rank 2. The 3 it must match is two links away.

### Cost

There are `mn` cells. Sorting them takes O(mn log(mn)) time. Each cell is then joined and looked up a few times. Halving the path to the root keeps each of those within O(log(mn)) on average, so the sort's bound covers them. The sorted list of cells takes O(mn) space.
