## Count the moves edge by edge

A coin can travel a long way, and many coins can pass through the same node. Following each coin is hard, because we must first decide which coin goes where.

So don't follow coins. Every move takes one coin across one edge, the line between a node and its parent. If we know the moves on each edge, we add them up.

### What one edge must carry

Pick one edge and look at the branch below it. In the end, that branch must hold one coin per node. If it holds more coins than nodes now, the spare ones must leave. If it holds fewer, the missing ones must come in. The edge above it is the only way in or out.

So the moves on an edge are at least the gap between the branch's coins and its nodes. The picture below runs this on the fourth example. Watch the number that appears beside each edge.

<figure data-figure="one-edge"></figure>

### Why the gaps are enough

The gaps can't be beaten, but can we always reach them? Yes. No edge ever needs coins in both directions: a branch is either short or has some to spare. A node that is empty at first waits until coins reach it, then passes on what the next branch needs. So no edge carries more than its gap, and the total of the gaps is the fewest moves.

### Cost

**Time** is O(n²) in the worst case. A node is counted again for every edge above it. On a chain of 100 nodes, that makes 99 + 98 + … + 1 = 4,950 counts.

**Space** is O(h), where h is the height of the tree, for the calls still open. On a chain, h is n.

## Settle each branch on the way up

The first method counts the lower nodes again and again. But a branch is only a node and the branches of its two children. If the children already know their coins minus nodes, their parent doesn't have to count them again.

Call that number the surplus: a branch's coins minus its nodes. A node's surplus is its own coins, plus both children's surpluses, minus one for the coin it keeps. A missing child counts as 0. Below zero means the branch needs coins from above.

So each node does two things, after both its children are done:

1. Add the moves on its two child edges: the size of each child's surplus, without the sign.
2. Hand its own surplus to its parent.

The picture below runs it on the same tree. Watch the top node: 2 spare coins arrive from its right and go down to its left. Both edges are paid for, though its own surplus is 0.

<figure data-figure="settle"></figure>

Handling children before their parent is called a post-order walk, a kind of depth-first search.

### Why it is correct

Each surplus is right because the two below it were finished first. Every edge joins one child to one parent, so its moves are added exactly once. They are the same gaps as before, so the total is the same.

### The traps

On `left-empty5`, the root holds 5 coins and the other four nodes are empty. The answer is 6.

- Adding only the larger of the two child gaps returns 4. Each child edge carries its own coins, so both count.
- Counting only coins that go up returns 0. Here every coin travels down, and those moves count too.
- Forgetting the minus one also returns 0. Then an empty branch reports 0, as if it needed nothing.

### Cost

**Time** is O(n). Each node is visited once, with constant work.

**Space** is O(h) for the open calls. That is O(n) on a chain.
