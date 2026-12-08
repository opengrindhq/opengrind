## Compare every pair of land cells

Collect the land cells. Check every pair of them, and count the pairs that sit side by side. Each such pair hides two sides from the outline, since the side between them is not on the outline. With `L` land cells, the perimeter is `4 × L − 2 × (touching pairs)`.

This is correct, but it checks every pair of cells. With `L` up to 10,000 land cells, that is about 50 million pairs, so it is O(L²) time. That still runs at these limits, but it does far more work than the neighbour check below.

## Count open sides cell by cell

For each land cell, look at its four neighbours. A neighbour that is water, or lies off the grid, puts one side on the outline. A neighbour that is land puts nothing on the outline, because the side between them is shared by two land cells.

Add up these open sides over all land cells. The work per cell is constant, so the total is O(R · C) time for the grid, with O(1) extra space.

On the first example, `[[0, 1, 1], [1, 1, 0], [0, 0, 0]]`:

| Land cell | Open sides | Why |
|---|---|---|
| row 0, column 1 | 2 | top is off the grid, left is water |
| row 0, column 2 | 3 | top and right are off the grid, bottom is water |
| row 1, column 0 | 3 | left is off the grid, top and bottom are water |
| row 1, column 1 | 2 | right and bottom are water |

The total is 2 + 3 + 3 + 2 = 10, which matches the perimeter.
