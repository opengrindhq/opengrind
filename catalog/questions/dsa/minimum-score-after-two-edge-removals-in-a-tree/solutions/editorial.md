## Every pair of cut edges, using subtree XORs

There are only `n - 1` edges, so we can afford to try every pair. The hard part is knowing the three XORs without walking the tree again for each pair.

The plain way does walk it again. A tree of 1,000 nodes has about 500,000 pairs of edges. Walking all 1,000 nodes for each pair makes about 500 million visits. That is O(n³) time.

### One XOR for each cut

Hang the tree from node 0. Now every edge is the edge above exactly one node. Cutting it takes off that node and everything below it, which is called the node's **subtree**.

So we need one number for each node: the XOR of its subtree. XOR compares two numbers bit by bit and keeps the bits that differ. The order doesn't matter, so a node can fold its whole subtree into its parent in one go.

In the picture below, watch the nodes finish from the bottom up.

<figure data-figure="fold-up"></figure>

### The third piece comes free

XOR-ing the same number twice cancels it. So XOR can also take a part back out of a whole.

Say we cut above nodes `u` and `v`. There are two cases:

- **Separate:** neither node is below the other. The two subtrees are two of the pieces.
- **Nested:** one node is below the other. The lower subtree is a piece. The upper piece is the upper subtree with the lower one taken out.

In both cases, the last piece is the whole tree with everything cut off taken out.

### Which case is it?

We need to know whether `v` is below `u`, for every pair, in constant time. The order in which the walk visits the nodes answers it. The walk is a **depth-first search**: it finishes everything below a node before it goes elsewhere. So each subtree is one unbroken block of that order.

<figure data-figure="blocks"></figure>

Store each node's position and where its block ends. Then `v` is below `u` when `position[u] <= position[v] < end[u]`.

### Try every pair

Now each pair takes one check and a few XORs. Watch the colours in the tree and in the order. When one block sits inside the other, the outer piece loses the inner one.

<figure data-figure="every-pair"></figure>

### Why it's correct

Every edge is above exactly one node other than node 0, so the pairs of nodes are exactly the pairs of edges. Two subtrees are either nested or have no node in common, so the two cases cover everything.

The near miss is to treat every pair as separate. On `nested-cut-trap`, the best cuts are above nodes 1 and 3, and node 3 hangs from node 1. Node 3 then counts in two pieces, and the result is 2, not 1.

Node 0 must stay out of the pairs, because it has no edge above it. On `three-in-a-row`, letting it in invents an empty piece worth 0, and gives 1 where the answer is 2.

### Cost

The walk and the fold touch each node once. There are about n²/2 pairs, each with constant work, so the time is O(n²). The neighbour lists, positions, block ends and XORs take O(n) space.

The walk keeps its own stack in place of recursion. A line of 1,000 nodes would need about 1,000 nested calls, which is Python's usual limit.
