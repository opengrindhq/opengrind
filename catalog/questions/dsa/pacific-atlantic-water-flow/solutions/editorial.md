## Search from every cell

Take each cell in turn. From it, follow every downhill path, moving to a side neighbour that is not higher. Collect every cell that search reaches. If the set touches the top or left edge (Pacific) and the bottom or right edge (Atlantic), the starting cell is in the answer.

This is correct. But each of the `m × n` cells can start a search that visits up to `m × n` cells, so the time is O(m²n²) in the worst case. On a 200 by 200 island that is far too slow.

## Flood inward from both oceans

Turn the question around. Instead of asking where each cell can flow, ask which cells can receive water from each ocean.

Start one search from every Pacific edge cell: the top row and the left column. Move from a cell to any neighbour that is at least as high, because water flows downhill and so the reverse walk goes uphill. Do the same from every Atlantic edge cell: the bottom row and the right column. A cell that both searches reach can drain to both oceans.

Each cell is visited at most once per search, so the time is O(mn) and the space is O(mn).

On the first example, `heights = [[4, 2, 7], [3, 9, 1], [8, 5, 2]]`, the Pacific flood reaches the top row, the left column, and the 9 in the centre, because 9 is at least as high as the 2 and 3 next to it. The Atlantic flood starts on the bottom row and right column, and reaches the 9 through the 1 on the right edge. The cells in both floods are `[0, 2]`, `[1, 1]` and `[2, 0]`.
