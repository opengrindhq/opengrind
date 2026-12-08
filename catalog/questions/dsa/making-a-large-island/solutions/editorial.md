## Flip each zero and measure its island

Try every 0. Flip it to 1, flood-fill from it to find the size of the island it now joins, then flip it back. The answer is the largest size seen. Each flood fill can touch every cell, and there can be almost as many zeros as cells, so this is O(n^4) time for an n by n grid. It is correct, but far too slow at the largest sizes.

## Label the islands once, then add up each zero's neighbours

Flipping a zero does not change the size of any island that is not next to it. So measure every island once, and give it a label.

Scan the grid. When you find a 1 with no label yet, flood-fill from it, give the whole island the next label, and count its cells. Keep the sizes in a list indexed by label.

Then look at each 0. If it became a 1, it would join the islands on its four sides. Collect the distinct labels among those sides. A label can appear on two sides, so use a set to count each island once. The new island's size is one plus the sizes of those labels. The largest total is the answer. If the grid has no zeros, the answer is the largest island already there.

On the first example, `grid = [[1, 0, 1], [0, 0, 1], [1, 1, 0]]`, the islands are the top-left cell (size 1), the right column (size 2) and the bottom-left pair (size 2). The centre zero touches the right column and the bottom-left pair, so flipping it gives 2 + 2 + 1 = 5. No other zero does better, so the answer is 5.

The scan is O(n^2) time and space: each cell is visited a constant number of times.
