## One pass from the bottom up

A path can start at any node and end at any other. A tree of 30,000 nodes has about 450 million pairs of ends.

The simplest way is to try them all. Between two nodes of a tree there is exactly one path, so walk it and add up its values. That is O(n²) pairs, and each walk can take up to n steps. Far too slow. We need to score many paths at once.

### Every path has a highest node

Every path has one node closest to the root: its highest node. The path climbs up to it on one side and goes down on the other. Every other node on the path is only passed through, so the path uses at most one of that node's children.

The picture below tints the best path of the second example. Then it marks the highest node, and crosses out the child that node 5 can't also take.

<figure data-figure="highest-node"></figure>

So score each node as the top of a path. The best path with a node on top takes the node, the best way down its left side, and the best way down its right side. The answer is the largest of these scores, over every node. We call that score the node's bend.

### What a node hands up

The best way down from a node is its gain: the best path that starts at the node and goes down one side, or stops there. A node's gain is its value plus the larger of its children's gains. Only one side, because the path goes on up to the parent.

A gain below zero is never worth taking. A path that took it would score more without that side. So a negative gain counts as 0, which means "stop here".

A node needs both children's gains before its own turn. A stack walk lists every node before its children, so we go through that list backwards: children before parents. This order is called post-order. We use a loop and not recursion, because a chain of 30,000 nodes can overflow the call stack.

The picture below runs it on the second example. Each step works on one node, scores its bend, and writes its gain under it. Watch node −1: its gain is below zero, so it is crossed out, and node 5 takes only its left side.

<figure data-figure="gains"></figure>

The root ends it. Its left side hands up 4 and its right side 11, so its bend is −3 + 4 + 11 = 12. That is the answer.

### Why nothing is missed

Every path has exactly one highest node, and every node's bend is scored. A bend uses the best possible way down each side, so it is the best path with that node on top. So the best bend is the best path.

### The traps

The tempting slip is handing both sides up. A path that goes on to the parent can use only one side of a node. The picture below runs that mistake on `fork-below-root`.

<figure data-figure="fork"></figure>

It returns 15, but the answer is 11. The 15 adds up a "path" that forks at node 2.

Three more near-misses each fail a test. Scoring only paths through the root returns 8 on `subtree-beats-root`, where the best path, 4, 5, 3, never touches the root. Never letting a path bend returns 11 on `bent-at-top`, where the best path is 6, 4, 7 for 17. And starting the best at 0 fails `example-3`, where every value is negative and the answer is −1. Start it at the root's value instead.

### Cost

Each node is pushed, popped and scored once, with constant work, so the time is O(n). The list of nodes, the stack and the gains take O(n) space.
