## Write level by level, with a placeholder for each gap

A tree has a shape as well as values. The string must carry both, and a fresh codec must read the shape back with nothing else to go on.

The first idea is to write the values level by level, top to bottom and left to right. The reader then fills each node's two child slots in that order. The picture below tries it on the third example, where node 3 has only a right child, 1.

<figure data-figure="values-only"></figure>

The values come back in the same order, but 1 lands on the left. A list of values can't say which slots were empty. So two different trees, such as `[1, null, 2]` and `[1, 2]`, write the same string, and no reader can tell them apart.

The fix is to write the gaps too. Walk the tree level by level with a queue, a line where the first item in is the first one out. Take the next item from the front. For a node, write its value, then put both its child slots at the back of the queue, even an empty one. For an empty slot, write a placeholder, `#`, and add nothing.

The picture below writes the third example. The queue sits over the tokens written, so each item lines up with its own token. Watch the empty boxes: each one becomes a `#` in the same column.

<figure data-figure="write-level-order"></figure>

The string is `8,3,6,#,1,#,#,#,#`. Each node put exactly two slots in the queue, so each node is followed, later, by exactly two tokens for its children. This walk is breadth-first search, and the placeholders are often called null markers.

Reading it back uses the same queue. The first token is the root. Then take the next node from the front of the queue and give it the next two tokens, left first. A value becomes a new node and joins the back of the queue. A `#` leaves that slot empty.

The picture below rebuilds the tree from that string. Watch the queue: it holds the same nodes, in the same order, as the writer's queue did, with the gaps left out.

<figure data-figure="rebuild"></figure>

### Why the same tree comes back

After the root, the writer's tokens come in pairs, one pair per node, in the order the nodes left its queue. The reader's queue sends out the same nodes in the same order, because it adds each child at the moment the writer did. So every pair reaches the node it belongs to. A gap's token is used up as half of its parent's pair, and nothing is queued for it, so writer and reader stay in step.

An empty tree writes a single `#`, and the reader returns an empty tree at once.

Two near misses fail. Writing only the values loses the gaps, as the first picture showed; the `right-gap` test catches it. Reading the right child before the left swaps every pair; `five-balanced` comes back as its mirror image.

A depth-first version with recursion also works: write each node, then its left subtree, then its right, with a `#` for each gap. But on the `deep-chain` test, a line of 9,000 nodes, the recursion goes 9,000 calls deep and can overflow the call stack. The queue walks the same chain in one loop, with no deep calls.

### Cost

Each node leaves the queue once, and so does each gap. A tree of n nodes has n + 1 gaps, so the string holds 2n + 1 tokens. Writing and reading are both O(n) time. The queue and the string each hold O(n) items, so the space is O(n).
