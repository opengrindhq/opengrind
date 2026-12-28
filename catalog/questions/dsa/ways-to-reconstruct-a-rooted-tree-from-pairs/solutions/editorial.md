## Order by degree and attach each node to its nearest earlier partner

A pair says that one node is above the other. It doesn't say which one. Most of the work is finding out who goes on top.

You could try every tree on the nodes and compare its ancestors with the pairs. But four nodes already have 64 rooted trees, and ten nodes have a billion. We need to build the right tree directly.

### Find the root

The root is above every other node, so it must be paired with all of them. The picture below counts the pairs of each node in the first example. Each pair adds one to both its nodes. Watch for a row that fills up.

<figure data-figure="counts"></figure>

If no node is paired with all the others, no tree fits. That is what happens in the second example.

### Put every ancestor first

The counts tell us more than the root. Take a node and any ancestor of it. Every other partner of the node is above it or below it, on one path with that ancestor. So the ancestor is paired with it too. An ancestor never has fewer pairs than a node below it.

So put the nodes in order, most pairs first. A node's number of pairs is called its degree. Leave ties for later. Every partner that comes before a node is now above it, and the last of those is the lowest. That one is the parent.

Watch the blue and green nodes in the picture below. Those are the partners a node finds before it, and green is the last.

<figure data-figure="attach"></figure>

### One tree or more

Nodes 4 and 5 have the same number of pairs, and one is the parent of the other. Then they have exactly the same other partners. Swap them, and every pair still holds. So more than one tree fits.

<figure data-figure="swap"></figure>

If every parent has more pairs than its child, nothing can move. For each pair, the node with more pairs must be on top, so each node's ancestors are fixed, and so is the tree.

A tie alone is not enough. In the third example, nodes 4 and 5 tie, but they are not a pair. Neither can be above the other.

<figure data-figure="no-swap"></figure>

### Check the tree at the end

The build gives every node a parent, even when no tree fits. The picture below runs it on the test `tangled-pairs`. Watch what is above node 3, and compare the two rows of counts.

<figure data-figure="extra-link"></figure>

So we check the finished tree in two ways. Every pair must join a node and one of its ancestors. And the ancestors of all the nodes, added up, must be as many as the pairs. (Each pair is counted once, at its lower node.) Together these say that the tree has every pair and nothing more.

This check is enough. If any tree fits, ancestors come first in our order, ties aside. So the build finds that tree or one with tied nodes swapped. When the check fails, the answer is 0.

### Cost

Let N be the number of nodes and P the number of pairs. Reading and checking the pairs takes O(P). Each node looks at its partners once and copies its parent's ancestors, which is at most N items each. That is O(N²) for all nodes, so the time is O(N² + P). The sets of partners and ancestors take O(N²) space. With 500 nodes that is 250,000 items.
