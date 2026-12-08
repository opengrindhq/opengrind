## Scan each block, then split

For a block, look at every cell. If they all match, the block is one leaf. Otherwise make a node and build its four quarters the same way. Each level of the tree scans every cell once, and there are about log2(n) levels, so the time is O(n² log n). At the largest grid, 64 by 64, that is a few tens of thousands of reads, which is fast enough, so this method is a fine first answer.

## Build the four quarters, then combine

Build the four quarters of a block first. A block is uniform exactly when all four quarters are leaves with the same value. If they are, return one leaf with that value and drop the children. Otherwise return a node holding the four quarters.

Each block is built once and does constant work on its four quarters, so the time is O(n²), and the output has about 4n²/3 nodes.

On `grid = [[0, 0, 1, 1], [0, 0, 1, 1], [1, 1, 1, 1], [1, 0, 1, 1]]`, the top-left quarter is all 0, so it is leaf 0. The top-right and bottom-right quarters are all 1, so each is leaf 1. The bottom-left quarter is `[[1, 1], [1, 0]]`. Its cells are 1, 1, 1, 0, which are not all equal, so it stays a node with four leaf children. The root's four quarters are not all leaves with one value, so the answer is the list `[0, 1, [1, 1, 1, 0], 1]`.
