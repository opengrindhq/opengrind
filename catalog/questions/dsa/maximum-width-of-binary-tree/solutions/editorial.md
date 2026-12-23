## Pad every missing child with an empty spot

The width of a row includes empty spots, but the tree doesn't store them. A row's two end nodes may hang from different branches, and neither knows how far away the other is.

The simplest way is to make the empty spots real. Build each row in full. Start with one spot holding the root. Then give every spot two spots in the next row, one for each child. A missing child leaves its spot empty, and an empty spot leaves two empty spots below it.

Now a row can be measured by looking at it. Find its first and last filled spots. The width is `last - first + 1`.

The picture below does this on the third example. Watch how long each row gets, and how few of its spots hold a node.

<figure data-figure="every-spot"></figure>

It is correct, because these are the spots a full tree would have. But each row is twice as long as the one above. The last picture step holds 16 spots for a single node. With 40 rows, the last one alone has over 500 billion spots.

So this takes O(2^h) time and space, where `h` is the number of rows. It only works on shallow trees.

## Track each node's position, one row at a time

Look at the numbered spots again. The two spots under spot `p` are always `2p` and `2p + 1`, because each of the `p` spots before it also has two below it.

So a node can work out its children's spots from its own. The root is at 0. A left child is at twice its parent's spot, and a right child is one further. The empty spots never need to be stored, because they show up as a gap between two numbers.

Keep one row at a time, as a list of nodes with their spots, from left to right. The first and last entries give the width. Then collect the children, left before right, as the next row. Finishing one row before starting the next is called breadth-first search, or BFS.

The picture below runs this on the same tree. Watch node 3. It is at spot 2, so its right child, 2, goes to spot 5.

<figure data-figure="positions"></figure>

### Keeping the numbers small

The spots double on every row. In a chain of right children, the numbers no longer fit in 64 bits after 64 rows or so.

But a width only needs the distance between two spots. So count each row's spots from its first node: subtract `first` before doubling. In the picture, node 2 is at spot 5. Counted from the first node of its row it is at 0, so its right child goes to 1, not 11.

This moves every spot in the next row left by the same amount, so no width changes. Now the largest number in a row is less than twice the width of the row above, however deep the tree is.

### Why it's correct

Every node gets the spot a full tree would give it, moved left by the same amount as the rest of its row. So the last spot minus the first, plus one, counts exactly the spots between the two end nodes, both included. Every row is measured, so the widest can't be missed.

Counting the nodes is the usual slip. On `[1, 2, 3, 4, null, null, 5]` the bottom row has two nodes, but its width is 4.

### Cost

Each node joins one row and is read once, so this is O(n) time for `n` nodes. The lists hold two rows at most. A row can hold about half the nodes, so this is O(n) space.
