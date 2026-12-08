## Search from each land cell

For every land cell, run a search through land and see whether it reaches a cell on the outer edge. If it never does, the cell is an enclave. This is correct, and each search is simple. But a 500 by 500 grid can hold about 250,000 land cells, and each search can visit all of them again. The work is O((mn)²) time in the worst case, which is far too slow.

## Flood from the edge once

A land cell can walk off the grid exactly when some walk of land reaches a land cell on the border, since border land walks off in one step. So instead of asking about each cell, ask which land cells the border can reach.

Start a breadth-first search from every land cell on the border at the same time. Move only up, down, left and right, and only onto land you haven't reached. When the search finishes, every land cell it reached can walk off. The rest are enclaves, so count them. Each cell is queued at most once, so the search takes O(mn) time and space.

Here is the first example, a 4 by 4 grid:

| Step | Starting cells | What the flood adds | Still unreached land |
|---|---|---|---|
| Start | (2, 3) and (3, 0), both on the edge | nothing new, since their land neighbours are all sea | (1, 1), (1, 2), (2, 1) |
| Finish | — | — | 3 |

The three unreached cells are the enclaves, so the answer is 3.

Moving diagonally is not allowed. A flood that did would reach land that only touches an edge cell at a corner, and count too few enclaves.
