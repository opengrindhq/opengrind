## Try every node as the answer

Both targets sit somewhere below the answer, but a node doesn't say where they are. So the plain way is to ask every node.

For each node, search its subtree for `p`, then for `q`. A node counts as part of its own subtree. A node that holds both is a common ancestor. All such nodes lie on one path from the root down to the answer, so the deepest of them is the answer. A node no deeper than the best so far can't beat it, so it needs no search.

The picture below walks the first example. Watch the grey: it marks every node a search looked at. The search from the root looks at almost the whole tree, and the ones after it look again at the same nodes.

<figure data-figure="every-candidate"></figure>

It is correct, because every node is tried. But it never uses the order of the values. A search that misses its target looks at the whole subtree. On a tree that is one long chain, with both targets at the bottom, each search runs from its node down to the bottom. The searches add up to about n²/2 nodes. That is O(n²) time in the worst case. The list of nodes and the search's stack take O(n) space.

## Walk down from the root

In a search tree, every value in a node's left subtree is smaller than the node, and every value in its right subtree is larger. So comparing `p` and `q` with one node tells you which side each is on, with no search at all.

Start at the root. If both targets are smaller than the current node, both are in its left subtree. The right subtree holds only larger values, so neither is there. The node is a common ancestor, but a lower one exists on the left, so go left. If both are larger, go right for the same reason. Otherwise the two are not on the same side, and the walk stops: this node is the answer.

The picture below runs this on the first example. Watch the crosses: each step rules out a whole side of the tree without looking inside it. Compare it with the picture above, where every node was searched.

<figure data-figure="walk-down"></figure>

### Why it stops at the right node

Every node the walk passes has both targets below it, so the answer is never above the walk. The walk stops at the first node where the targets don't lie on one side. That happens in two ways. Either one target is smaller and the other larger, as at 40 in the first example. Or one target is the node itself, as in the third example, where the walk stops at 40 because `p` is 40. Either way, every node lower down sits on one side only, so none of them has both. The stopping node is the lowest one that does.

Two near-misses break this. Going left when both values are at most the node, not strictly smaller, walks past a target that is the node itself. On `ancestor-is-answer`, with targets 80 and 70, it steps below 80 and runs off the bottom of the tree. And remembering the node above, then returning it, gives an answer one level too high: on `answer-below-root` it returns 30 where the answer is 40.

### Cost

The walk visits one node per level and never comes back up. That is O(h) time, where h is the height of the tree: about log n on a balanced tree, and n on a chain. It keeps only the current node, so the space is O(1).
