## Try every path

Every step offers up to three cells, so paths branch fast. A wide grid has far more of them than we could ever list. We also need two answers at once: all the paths, and those that visit `(a, b)`.

Start with the slow way, because it shows what is wasted. From a cell, walk on to every cell of the next column that one step can reach. Carry a note of whether the path has visited `(a, b)`. In the last column, the path counts only if it is in row 0.

The picture below walks the first example, a grid 3 columns wide and 2 rows high. Watch column 2: both of its cells turn up twice.

<figure data-figure="every-path"></figure>

It is correct, because it tries every legal step from every cell. But each column can multiply the number of paths by up to 3. That is O(3ʷ) time, and O(w) space for the calls that are waiting. It is far too slow for 1,000 columns.

The waste is in the repeats. Two paths that meet at a cell have the same choices from there on, and we walk them all again.

## Count column by column

We don't need the paths themselves, only how many reach each cell. A path can enter `(x, y)` only from column `x - 1`, and only from row `y - 1`, `y` or `y + 1`. So the count for a cell is the sum of at most three counts in the column before it.

Give the start cell 1, then fill the grid from left to right. The picture below does this for the third example, a grid 5 columns wide and 3 rows high. Each step adds up the blue cells to fill the purple one.

<figure data-figure="ways-in"></figure>

The end cell holds 9, so `total` is 9. Working out each small answer once and building on it is called dynamic programming.

### Paths through one cell

The count at `(2, 1)` is 2, but that is not `through`. It says how many paths arrive there. Some cells can be reached and still lead nowhere, because no steps are left to come back down.

So we also need the number of ways to finish from `(a, b)`. Count those with the same rule, from the end back to the start. Each cell adds up the cells it can step to.

<figure data-figure="ways-out"></figure>

Now split each path through `(a, b)` into a way in and a way out. The choices after the cell don't depend on how the path got there. So every way in goes with every way out, and the two counts multiply.

<figure data-figure="join"></figure>

### Why it is correct

Each path takes exactly one last step into a cell, so no path is missed or counted twice. The column before is complete when we read it. A path visits `(a, b)` at most once, since it is in column `a` only once. That is why each pair of halves is exactly one path.

Multiply the counts, don't add them. In the third example 2 + 2 and 2 × 2 are both 4, so that mistake passes. A grid 7 columns wide and 2 rows high, with the cell `(3, 1)`, shows the difference: 4 × 4 is 16, but 4 + 4 is 8.

The other trap is the edge. Rows below 0 and above `h - 1` don't exist, so they add nothing. If paths could leave a grid 4 columns wide and 1 row high, the count would be 7 instead of 1.

Take the remainder after every sum, so the numbers stay small. The product of two remainders can still pass 32 bits. In JavaScript it can also pass the largest exact integer, so that solution multiplies with `BigInt`.

### Cost

Both passes visit every cell once and do constant work there, so the time is O(w × h). For the largest grid that is 600,000 cells in all. The two grids of counts take O(w × h) space.

Each pass reads only the column next to it. So you could keep just two columns at a time, and save the count when you pass column `a`. That brings the space down to O(h).
