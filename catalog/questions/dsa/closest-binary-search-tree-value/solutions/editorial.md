## Check every node

The target may not be in the tree at all. Then there is no exact match to find, and any node might be the closest.

The plain way is to measure them all. Visit every node, work out its distance to the target, and keep the best node so far. When two nodes are equally close, keep the smaller value.

The picture below does this on the fourth example, where the target is 17. Watch the distances fill in, one node at a time.

<figure data-figure="every-node"></figure>

It is correct, because no node is skipped. With n nodes that is O(n) time. The nodes still waiting to be visited take O(h) space, where h is the height of the tree.

But look at 50 and 60. Both are larger than the root, 40, which is already too large. Measuring them was wasted work.

## Walk one path toward the target

At any node, the values on the side away from the target are all farther from it than the node itself. So measure the node, and that whole side can be skipped.

Take the root, 40, with a target of 17. Everything in its right subtree is larger than 40, so it is even farther from 17. Only the left subtree can hold something closer. If the target is larger than the node, the same argument rules out the left subtree.

So start at the root and keep the best node seen. At each node, measure it, then go left if the target is smaller than its value and right otherwise. Stop when there is no child to go to. This is a binary search on a tree.

The picture below runs it on the same example. Watch the crosses: each one is a node ruled out without being measured.

<figure data-figure="one-path"></figure>

Four nodes are measured instead of eight.

### Why nothing is missed

Every node is either measured or crossed out. A node is only crossed out when a measured node is strictly closer to the target. So the closest value is always among the measured ones, and so is any value that ties with it.

If the target equals a node's value, that node is 0 away and nothing can beat it. The walk goes on to the right, but the best stays.

### Two near-misses

The last node on the walk need not be the closest. In the picture the walk moves from 12 to 30, which is farther, because the right side of 12 could still hold something closer. It ends at 22, but the answer is 12. On `last-node-trap`, returning the last node gives 6 where the answer is 4.

Ties need care too. On `tie-smaller-wins` the target is 10, and 8 and 12 are both 2 away. Taking a new node whenever it is at least as close returns 12. The answer is 8.

### Cost

The walk measures one node per level and never comes back up, so it takes O(h) time. That is about log n on a balanced tree, and n on a tree that is one long chain. It is a loop that keeps two nodes, so the space is O(1).
