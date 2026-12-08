## Track each node's position, one row at a time

Give every node a position number, the way a full tree would number its spots. The root is 0. A left child is at twice its parent's position, and a right child is at twice that plus one. Empty spots need no storage, because the gaps show up in the numbers themselves.

Walk the tree one row at a time, keeping each node with its position. A row's width is its last position minus its first, plus one. The answer is the widest row.

Walk through the second example, `[6,1,8,4,null,null,9]`. The root 6 is at 0. Its children are 1 at position 0 and 8 at position 1. The next row has 4 under 1, so 4 is at 0, and 9 under 8, so 9 is at 3. The bottom row runs from 0 to 3, so its width is 4. That is the answer.

To keep the numbers small on a deep tree, each row measures its positions from its own first node. A child's number is then at most twice the width of the row above it, and that width is at most the answer, so the numbers stay within about twice a 32-bit value. The shift does not change the width, because every position on a row moves by the same amount.

Each node is visited once, so the time is O(n), and the row lists hold at most n nodes, so the space is O(n).

## Pad every missing child with an empty spot

Build each row as a full row of spots, putting an empty spot wherever a child is missing. Measure each row from its first filled spot to its last, and keep the widest. This is correct, because the spots are exactly the positions a full tree would have.

But every row has twice as many spots as the row above. A tree 40 rows deep needs about a trillion spots on its last row. That is far too slow and too large for the deep tests, so this only works for shallow trees.
