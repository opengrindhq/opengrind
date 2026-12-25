## Add up the larger values for each node

A node needs every larger value in the tree, and those can be anywhere: under it, above it, or on the other side of the root.

The simplest way is to look everywhere. Walk the tree once and write every original value in a list. Then take each node in turn, add up the values in the list that are larger than it, and add that to the node.

The list matters. Once a node changes, its original value is gone from the tree. If later sums read the tree, they would add the new numbers.

The picture below runs this on the first example. Watch the orange values: most of them are found and added again for every node.

<figure data-figure="check-all"></figure>

It is correct, because every node is compared with every value. But `n` nodes each read a list of `n` values. That is O(n²) time, and O(n) space for the list. With 100 nodes it is only 10,000 comparisons, but the same sums are worked out over and over.

## Walk from the largest value down, keeping a running total

Suppose we visit the nodes from the largest value to the smallest, and keep a total of the values so far. When we reach a node, the total already holds every larger value. We add the node's own value, and the total is its new number.

A search tree gives us that order for free. Larger values are on a node's right and smaller ones on its left. So visit the right side, then the node, then the left side. This is a reverse in-order traversal.

The picture below runs it on the first example. The row under the tree shows the order: the values fall while the total rises.

<figure data-figure="largest-first"></figure>

### Why the total is always right

Nothing is visited before a node except the values larger than it, and none of those is left out. So at each node the total is exactly the sum it needs.

It is tempting to add only the node's own right subtree. That misses the larger values above it. In `[4, 2, 6, 1, 3, 5, 7]`, node 2 has only 3 on its right, so that method gives it 5. The 4, 5, 6 and 7 are larger too, and the right answer is 27.

The order matters as much. Walking left first meets the smallest values first. On `[9, 4]` it leaves 4 as 4 and turns 9 into 13, when 9 should stay and 4 should become 13.

Inside a visit, read the node's value before you write the total into it. The other way round, the original value is lost and never reaches the total.

### Cost

Each node is visited once, with constant work, so this takes O(n) time. The space is the recursion depth, which is the height of the tree. That is about log n for a balanced tree, and O(n) when the tree is one long chain.
