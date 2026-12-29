## Keep or remove each edge, bottom up

Every edge we keep uses up room at both of its ends. So a choice at one node changes what its neighbours can still keep, and their neighbours after them.

The simplest way is to try every set of edges and keep the best one that obeys `k`. It is correct, but each edge doubles the number of sets. A tree with only 41 nodes already has about a trillion of them.

A quicker idea is to keep the heaviest edges first. Think of each node as having `k` slots, one for each edge it may keep. The picture below runs this idea on a path of four nodes with `k = 1`.

<figure data-figure="heaviest-first"></figure>

It ends with 10, but the two outer edges give 18. The weight of an edge doesn't show what it blocks nearby.

### Decide about one edge

Hang the tree from node 0. Every other node now has one edge above it, to its parent. The edges below it lead to its children.

Look at one node and the edge above it. The rest of the tree can affect this node's part in only one way: that edge is kept and takes a slot, or it is removed and doesn't. The picture below tries both for the top edge of the first example.

<figure data-figure="two-cases"></figure>

So each node needs just two totals for its part of the tree. `removed` is the best total when the edge above is removed. `kept` is the best total when it is kept, without that edge's own weight.

### Turn each edge into a gain

Take an edge of weight `w` down to a child. If we remove it, the child's part gives `removed`. If we keep it, we get `kept + w`. The difference is the edge's **gain**.

Now a node's choice is easy. Start with all its child edges removed. Then keep the edges with the largest gains, as many as there are free slots, and stop at a gain of zero or less. There are `k` free slots when the edge above is removed, and `k - 1` when it is kept.

Storing the best totals for small parts and building larger ones from them is dynamic programming. On a tree it is often called tree DP.

### Children before parents

A gain needs the child's two totals. So every child must be finished before its parent. Walk down from node 0 with a stack, and list each node as it is taken.

<figure data-figure="list-nodes"></figure>

Read from right to left, the list gives every child before its parent.

### The whole pass

The picture below takes that list from its end. A step on an edge works out one gain. A step on a node uses the gains to fill in its two totals. Watch node 1, where a second slot makes a difference, and then the top edge.

<figure data-figure="leaves-up"></figure>

The top node has no edge above it, so its `removed` total is the answer: 17.

### Why it is correct

The parts below two different children share no nodes. Once we decide on the edges to them, the parts don't affect each other. So the gains simply add up, and the largest positive ones give the best sum.

Three slips are easy to make:

- **Forgetting the slot above.** If `kept` also uses `k` slots, `path-trap` returns 28 instead of 18.
- **Keeping an edge that loses weight.** Without the check for a positive gain, `example-1` returns 16 instead of 17.
- **Choosing by weight.** A heavy edge can have a small gain, because keeping it may push out a good edge just below. Sorted by weight, `heavy-edge-small-gain` returns 10 instead of 17. Sort by gain.

### Cost

Listing the nodes takes O(n) time. Each edge gives one gain, and each node sorts its own gains. All the sorting together is O(n log n), and the worst case is one node joined to all the others. The neighbour lists and the totals take O(n) space.

Two details matter at full size. The total can reach almost 10¹¹, so C++ and Java need a 64-bit integer. And the tree can be one path of 100,000 nodes, where a recursive walk could overflow the call stack. The list avoids that.
