## Mark the X, then compare

Two rules apply here, and they ask for opposite things. Diagonal cells must be non-zero, and all the others must be 0. So for each cell we first need to know which rule it follows.

The simplest way is to draw the X ourselves. Take a second grid of the same size, filled with zeros, and write a 1 in every diagonal cell.

Row `i` has one cell on the first diagonal, in column `i`. Its cell on the second diagonal is just as far from the right edge, in column `n - 1 - i`. The picture below marks both, one row at a time.

<figure data-figure="mark"></figure>

Now lay the input beside the marks. Where the mark is 1, the input needs a non-zero value. Where it is 0, the input needs a 0. Each step below compares one row.

<figure data-figure="compare"></figure>

Both diagonals of that grid are full. A single 5 off the diagonals is enough to make the answer `false`, so checking only the diagonals would miss it.

Comparing reads at most n² cells, so the time is O(n²). The second grid takes O(n²) space. For a 100 by 100 input, that is 10,000 extra values.

## Check every cell against its diagonal rule

The second grid only answers one question: is this cell on a diagonal? A cell's own row and column numbers already tell us.

On the first diagonal, each step goes one row down and one column right. It starts at row 0, column 0, so the two numbers stay equal.

On the second, each step goes one row down and one column left. One number grows by 1 as the other shrinks by 1, so their sum never changes. It starts at row 0, column `n - 1`, so the sum is always `n - 1`.

So visit each cell once, work out its rule, and check its value. The picture below does this for a grid that passes. Watch the middle cell: it is on both diagonals, but it is still one cell with one rule.

<figure data-figure="walk"></figure>

The first broken rule settles the answer. In the third example the first diagonal is full, but the top right corner holds 0. Its numbers 0 and 2 add up to `n - 1`, so it is on the second diagonal. We return `false` at the third cell and read no more.

### Why it's correct

Every cell is on a diagonal or off both, so exactly one rule applies to it. If some cell breaks its rule, the grid isn't an X, and we return `false`. If we reach the end, every cell kept its rule, and that is what the question asks for.

### Half the grid is not enough

The shape of an X is the same upside down. It is tempting to check the diagonals in the top half and trust the bottom half to match. The picture below runs that idea.

<figure data-figure="top-half"></figure>

The positions mirror each other, but the values don't have to. The 0 in the bottom right corner is never checked.

### Cost

Each of the n² cells is checked at most once, with constant work, so the time is O(n²). A grid that passes needs every cell read, because any one of them could break the X. Only a few variables are kept, so the extra space is O(1).
