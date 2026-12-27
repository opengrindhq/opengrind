## Branch on the busiest node

Every edge needs one of its two ends in the cover. The hard part is that a node that looks like a great pick can be the wrong one.

The simplest way is to check every set of nodes and keep the smallest that covers all the edges. That is correct, but `n` nodes make `2^n` sets. With 24 nodes that is about 17 million sets, each checked against up to 60 edges. That is about a billion checks, which is too slow.

A quicker idea is greedy: keep taking the node with the most uncovered edges. The picture below runs it on the fourth example. Watch node 1, the first node it takes.

<figure data-figure="busiest-first"></figure>

Node 1 has the most edges, yet the best cover leaves it out. After taking it, the ring of six nodes still needs three more. So we can't commit to node 1. We have to ask what happens without it.

### A node is in, or its neighbours are

If a node is left out, each of its edges must be covered by the other end. So all of its neighbours are in the cover. That gives exactly two cases for any node, and the picture below shows both for node 1.

<figure data-figure="in-or-out"></figure>

Either case leaves a smaller graph with the same question. So solve both with the same function, add the nodes just taken, and keep the smaller total. This is a branching search.

We branch on the busiest node because its second case settles the most nodes at once. Any node would give the right answer, only more slowly.

### A node with one edge needs no choice

Suppose a node has one uncovered edge left. One end of that edge must be taken. The node itself would cover only this edge. Its neighbour covers this edge and perhaps others.

So take the neighbour. In any cover that uses the node instead, swap the two: the cover gets no larger, and every edge stays covered. The picture below runs the code on a graph where this rule does all the work.

<figure data-figure="one-edge-left"></figure>

Greedy would start with node 1 here and end with 4 nodes. The answer is 3.

### The whole search

The picture below runs both rules on the fourth example. The tree under the graph records each choice. Watch the two totals meet at the top box.

<figure data-figure="both-ways"></figure>

Eight boxes were enough, where checking every set of seven nodes would take 128.

### Why nothing is missed

At a busy node, both cases are tried, and there is no third. At a node with one edge, the swap shows that some smallest cover takes the neighbour. So the smallest total always survives.

Both halves of the second case matter. All the neighbours must be counted, not one. On a triangle, counting one gives 1 instead of 2.

### Cost

When we branch, the node has at least two uncovered edges. Putting it in removes one node. Leaving it out removes at least three: the node and two or more neighbours. The number of calls then grows by a factor of at most about 1.47 for each extra node.

Each call looks at up to `n` nodes. Neighbours are bits of one number, so counting a node's uncovered edges is a single step. The time is O(n · 1.47^n). For 24 nodes, `1.47^24` is about 10,000, far below 17 million.

Up to `n` calls are open at once, and each keeps a list of the nodes left. So the space is O(n²).
