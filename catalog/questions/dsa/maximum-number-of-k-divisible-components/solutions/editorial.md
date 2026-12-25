## Try every set of cuts

There are many ways to break up a tree, and one bad piece spoils the whole split. Cutting one edge also changes the pieces on both sides, so it is hard to see where to start.

The simplest way is to try everything. Each edge is either cut or kept. For each choice, add up every piece and check that its total is divisible by k. Keep the most pieces seen.

The picture below does this for three nodes in a line, worth 3, 1 and 2, with k = 3. Watch which splits fail.

<figure data-figure="every-set"></figure>

This is correct, because no set of cuts is skipped. But every extra edge doubles the number of sets. With 20 edges there are already about a million. Finding and adding up the pieces of one split can take O(n²) here, so the time is O(2ⁿ × n²). The space is O(n).

## Pass remainders up, count the complete pieces

In that picture, every split that cut the edge 1–2 failed. The other edge made no difference. That is the way in: each edge can be decided alone.

Hang the tree from node 0, so every edge has a part below it. That part is a **subtree**: a node with everything under it. However it is cut further, its pieces add up to the same total. If they are all divisible by k, so is that total. So an edge may be cut only when the total below it is divisible by k.

The picture below asks this of two edges in the fourth example, then of all of them.

<figure data-figure="one-edge"></figure>

Adding up each subtree from scratch repeats work. A node's total is its own value plus the totals of the parts just below it. So take the nodes from the bottom up, and let each one hand its total to its parent.

Only the remainder after dividing by k matters. If a node ends with remainder 0, its piece is finished: count it and cut the edge above. It adds nothing to the parent. Otherwise the edge stays, and the remainder goes up.

In the picture below, watch node 1. It starts with remainder 3, which is no good alone, and node 4's remainder of 2 completes it.

<figure data-figure="count-up"></figure>

To get the order, walk outward from node 0 and write each node down when you reach it. Every node is then listed after its parent. Read the list backwards, and every node comes after all the nodes below it. Working up a tree like this is a **bottom-up depth-first search**.

### Why it's correct

No split can cut an edge whose lower part isn't divisible by k. So the most we can hope for is to cut every edge whose lower part is divisible by k, if that split is good.

It is. Each piece is a part divisible by k, minus smaller parts that are divisible by k too. What is left is still divisible. The piece at the top works the same way, because the total of all the values is divisible by k.

### Three near misses

- **Checking each node's own value** misses pieces made of several nodes. On `trap-path-sum` it gives 1, but nodes 1 and 2 add up to 3, so the answer is 2.
- **Counting cuts, not pieces,** leaves out the piece at the top. On `no-answer-path` nothing can be cut. That gives 0, but the whole tree is one piece.
- **Adding up whole values in 32 bits** overflows. On `triple-limit` the total is 3 × 10⁹, and the answer comes out as 2, not 3. Remainders stay below k, so they stay small.

### Cost

The walk looks at each edge twice, and the pass back takes each node once. The time is O(n). The neighbour lists, parents, order and remainders take O(n) space.

The walk keeps its own list of nodes to visit. A recursive one would go 30,000 calls deep on `large-deep-path` and could run out of stack.
