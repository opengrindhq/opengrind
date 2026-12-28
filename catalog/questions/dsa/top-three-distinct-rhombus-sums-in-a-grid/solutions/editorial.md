## Walk each border

A rhombus can sit anywhere in the grid and have many sizes. We need the sum of every border, and neighbouring rhombi share many of their cells.

The simplest way is to add up each border on its own. Take every cell as the centre, and grow the radius `k` until the rhombus would leave the grid. A single cell is a rhombus of radius 0, so its number goes straight into the sums.

The border has four sides, and two sides meet at each corner. Adding all four sides with both their ends would count every corner twice. So **each side counts the corner it starts on and stops just before the next one**. Every side then has exactly `k` cells.

The picture below walks a five by five grid. Watch the middle cell, where radius 2 fits as well.

<figure data-figure="walk"></figure>

The sums go into a set, which keeps each value once. Sort it in descending order and take the first three.

This is correct, because every rhombus is measured. But a border of radius `k` has `4k` cells, and most of them were already added for other rhombi. That is O(m × n × min(m, n)²) time. The set can hold a sum for every rhombus, so it takes O(m × n × min(m, n)) space.

## Diagonal prefix sums

The walk adds the same stretches of diagonal again and again. In the picture, the top side of the big rhombus had already been added for the rhombus around the cell above.

Every side lies along one diagonal. If we know the total of a diagonal up to any cell, **a side is one total minus another**: the total at the side's lowest cell, minus the total just above the side on that diagonal.

So first store those totals. Two sides run down and to the right, and two run down and to the left, so we need both directions. `down_right[i][j]` holds the sum of a cell and everything before it on its diagonal, going up and to the left. `down_left[i][j]` goes up and to the right.

Each entry is one addition, because the entry one row up already holds the rest. The picture below fills both, one row at a time.

<figure data-figure="totals"></figure>

A total that is stored once and subtracted later is called a prefix sum. Now look up the sides. The next picture takes the top and bottom sides from `down_right`. Red marks what lies above the side and is subtracted.

<figure data-figure="falling-sides"></figure>

The right and left sides come from `down_left` in the same way. Then the four sides are added, and the sum goes into the set. Watch the second 23 near the end: it is already there, so it changes nothing.

<figure data-figure="rising-sides"></figure>

### Why it is correct

Going clockwise, each side holds the corner it starts on and not the one it runs into. So the four sides cover the border with no gap and no cell counted twice. All centres and radii are tried, so no rhombus is missed.

Two slips are common. The first is subtracting the total at the side's highest cell instead of the one above it, which drops that cell. On `[[1, 9, 2], [3, 4, 5], [6, 7, 8]]` it loses the 24. The second is keeping repeated sums. On a three by three grid of 2s that gives 8, 2, 2, but the answer is 8, 2.

### Cost

Filling the totals takes O(m × n) time. Each rhombus then costs four subtractions, whatever its radius. A centre has at most `min(m, n)` radii, so there are O(m × n × min(m, n)) rhombi, and that is the time to sum them.

The totals take O(m × n) space. The set can grow to one entry per rhombus, so with it the space is O(m × n × min(m, n)). For a 50 by 50 grid that is about 22,000 sums. Keeping only the three largest different sums, instead of the set, brings the space down to O(m × n) and saves the sort.
