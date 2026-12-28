## Add each node into its parent

Every node needs a sum, and the sums near the top cover a lot of nodes. The hard part is getting them all without adding the same values again and again.

The simplest way does add them again. Take each node in turn, walk everything below it, and add up the values. It is correct, but a value is read once for every node above it. In a chain of 100,000 nodes that is about 5 billion reads, or O(n²) time.

### Use the children's sums

Look at what one of those walks adds up: the node's own value, everything under the left child, and everything under the right child. The last two are the children's own sums. So once those are finished, a node needs only its own value plus two numbers.

That fixes the order. A child must be finished before it is added into its parent. Visiting a tree with every child before its parent is called a post-order traversal, and there is an easy way to get such an order here.

### List the nodes, top to bottom

The answer has to be in level order, so start by listing the nodes that way. This walk is a breadth-first search: take the next node in the list, and put its children on the end. For each node, also note its parent's position in the list.

The picture below builds the list for the fourth example. Watch where the blue rows appear.

<figure data-figure="note-parents"></figure>

A child is added only when its parent is reached, so it always lands in a lower row. Now read the list from the bottom up. Every child comes before its parent.

### Go back up the list

Give each node its own value as a starting total. Then go from the last row up to the second, adding each node's total into its parent's. The root is left out because it has no parent.

Watch the purple row in the picture below. When a node's turn comes, its total is already finished.

<figure data-figure="add-upward"></figure>

The totals are stored in list order, so the column is the answer as it stands.

### Why it is correct

A node's children are all in lower rows. By the time we reach the node, each child has been added into it once, with a finished total. The two sides share no nodes, so nothing is missed or counted twice.

The direction matters. The picture below makes the same additions from the front of the list.

<figure data-figure="too-early"></figure>

Two levels are not enough to show this mistake. It needs a node with both a parent and a child, as in the chain of the second example, where the root gets -3 instead of -6.

A negative total must be added too. If you skip the -10 in the picture, the root ends at 33 instead of 23.

### Why not recursion

A recursive function can return each subtree's sum, and it is short to write. But on a chain of 100,000 nodes the calls go 100,000 deep. Unless the call stack is made very large, that overflows it. The sums would also need putting into level order afterwards. The list solves both.

### Cost

Each node is put on the list once and added into its parent once, with constant work each time. That is O(n) time. The nodes, the parent positions and the totals are three lists with one entry per node, so it is O(n) space.
