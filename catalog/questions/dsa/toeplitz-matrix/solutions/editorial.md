## Compare every pair of cells on each diagonal

A diagonal cuts across the rows, so its cells are never side by side. The first task is to tell which cells belong together.

Going one step along a diagonal adds one to the row and one to the column. So column minus row stays the same all the way down, and that number names the diagonal.

The simplest way uses it to collect each diagonal's values in a list. Then it compares every value in a list with every value in the same list. The first two that differ make the answer false.

The picture below shows the lists already collected, and checks one of them at each step.

<figure data-figure="every-pair"></figure>

It is correct, because no two cells of a diagonal go uncompared. But a diagonal of length L costs L × L comparisons. On a full 20 by 20 grid of matching diagonals, that comes to 5,340. The time is O(m n min(m, n)), since no diagonal is longer than the shorter side. The lists hold every cell once, so the space is O(m n).

## Compare each cell with the one diagonally up and to its left

If the first cell of a diagonal equals the second, and the second equals the third, then all three are equal. Nobody has to compare the first with the third.

So one comparison for each cell is enough: is it equal to the cell just before it on its diagonal? That cell is one row up and one column left, so we can read it straight from the grid and need no lists.

The picture below walks the same grid. Watch the grey cells: the top row and the left column have nothing before them, so the loops start at row 1 and column 1.

<figure data-figure="walk"></figure>

Six comparisons settled all twelve cells. One unequal pair would have been enough to stop, as the next picture shows. Its main diagonal is fine, and the clash is on the diagonal beside it. That is why a check of the main diagonal alone fails.

<figure data-figure="clash"></figure>

### Why it's correct

If some pair differs, its diagonal holds two values, so `false` is right. If no pair differs, equality carries from the first cell of each diagonal to its last, so every diagonal holds one value and `true` is right.

### The two ends are not enough

It is tempting to compare only the first and last cell of each diagonal. The picture below runs that idea on a grid where it goes wrong.

<figure data-figure="two-ends"></figure>

A 9 sits between two 1s, and this check never reads it. Comparing neighbours catches it at once, because the 9 is compared with the 1 before it.

### Cost

Every cell outside the top row and the left column is compared once. That is (m − 1) × (n − 1) comparisons, at most 361 here, so the time is O(m n). Only the two values being compared are held, so the extra space is O(1).
