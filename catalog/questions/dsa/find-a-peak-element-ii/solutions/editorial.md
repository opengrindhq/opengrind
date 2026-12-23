## Find the largest cell

A peak must beat its neighbours on all four sides, and the grid is in no order. One cell on its own tells you little about where a peak is.

But one peak is easy to name. The largest cell of the whole grid can't be beaten by anything. Touching cells are never equal, so it beats all its neighbours.

The picture below reads the fourth example, one row at a time.

<figure data-figure="scan"></figure>

This is correct, but it reads every cell. That is O(m * n) time and O(1) space. A 500 by 500 grid has 250,000 cells, and the question asks for O(m log n).

## Binary search on columns

We want a smaller part of the grid whose largest cell is a peak too. One column is enough to find it.

Read the middle column and find its largest cell. In the fourth example that is 14, and the 16 on its left is larger. So the left side holds a cell that beats the whole column.

<figure data-figure="wall"></figure>

The largest cell on that side is 16 or more, so the column can't beat it either. It is a peak, and we can drop the column and everything on the other side.

Now do the same with the columns that are left. Each look at a middle column ends in one of three ways:

- **The left neighbour is larger.** Keep the columns to the left.
- **The right neighbour is larger.** Keep the columns to the right.
- **Neither is larger.** The column's largest cell beats all four neighbours. Return it.

If both are larger, either side is safe. The code goes left. Halving what is left at each look is binary search, here over the columns.

The picture below runs it. Watch the orange cells: each one is why the search kept that side.

<figure data-figure="halve"></figure>

The first look also crosses out 20, the largest cell of the grid. That is fine, because we need only one peak. This search returns 18.

### Why a peak is always left

The columns still in play touch at most two crossed-out columns, one at each end. When we dropped each of those, we kept a cell that beats all of it, and that cell is still in play. So the largest cell in play beats both ends, and nothing in play beats it. It is a peak.

The columns can't run out. When one is left, its largest cell beats both sides, so the search returns it.

### The trap: any bump in the column

The cell must be the column's largest, not just larger than the cells above and below it. The picture below runs the version that stops at the first such bump, on `trap-local-column-peak`.

<figure data-figure="local-trap"></figure>

The 20 beats the 10 beside it, but not the 100 lower in that column. So the kept side has no cell that beats the whole column, and here it has no peak.

Going towards the smaller neighbour fails too. On `trap-wrong-direction`, the row 5, 2, 1, it drops the only peak.

### Cost

Each look reads one column of `m` cells and leaves at most half of the columns. That is O(m log n) time. A 500 by 500 grid needs at most 9 columns, about 4,500 cells. Only a few numbers are stored, so space is O(1).

Halving the rows instead, and reading a middle row each time, takes O(n log m). It is the better choice when there are many more rows than columns.
