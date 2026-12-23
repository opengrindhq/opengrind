## Link each node to its neighbours, then spread

The infection moves one link each minute. So a node falls ill at the minute equal to its distance from the start, counted in links. We need the largest of those distances.

The hard part is the way up. A tree node knows its children, but not its parent, and the infection goes both ways. The picture below goes only down from the start, on the test `down-only-trap`. Watch which nodes it never visits.

<figure data-figure="only-down"></figure>

It returns 2, but the last node falls ill at minute 3. The route to that node goes up through the root and down the other side.

We could find the route from the start to every node, one node at a time. That is correct, but each route may walk the whole tree. For `n` nodes that is O(n²) time, far too slow for 100,000 nodes. The infection itself never does this work: it reaches every node in one spread.

### Write down the links

To follow the infection up as well as down, give each node a list of its neighbours. Visit every node once, from the root. For each link, add the child to the parent's list and the parent to the child's list.

<figure data-figure="links"></figure>

Now the root no longer matters. The tree is an undirected graph: nodes joined by links that can be followed both ways.

### Follow the infection

Keep the infected nodes in a queue, a list where the first in is the first out. It begins with only the start, at minute 0. Take the next node from the queue and look at its neighbours. Each healthy one falls ill one minute later, and joins the end of the queue.

In the picture below, orange nodes are infected and still waiting in the queue. Blue ones have had their links followed. Watch the root: the infection reaches it from below, then goes down the other side.

<figure data-figure="spread"></figure>

The queue runs out when every node is infected. The latest minute we wrote down is the answer. This search, which visits the nearest nodes first, is called breadth-first search, or BFS.

### Why it's correct

The queue holds nodes in the order they fell ill. So all nodes from minute 1 are followed before any from minute 2. When we first reach a node, no shorter route to it can turn up later. Every node is reached, because a tree is all one piece.

Two details matter:

- **Skip nodes that are already infected.** Every link is in two lists, so each child leads straight back to its parent. Without the check, the parent would join the queue again, and the loop would never end.
- **Measure from the start, not the root.** On `far-leaf-trap`, the tree is only 3 links deep from its root. The infection starts on the other side, so it needs 4 minutes.

### Cost

A tree with `n` nodes has `n - 1` links. We visit each node once to write the lists, and once more to spread. Each link is looked at twice, once from each end. So the time is O(n). The neighbour lists, the minutes and the queue take O(n) space.

Both walks use a loop and not recursion. The test `left-chain` is one line of 100,000 nodes, deep enough for a recursive walk to run out of stack in some languages.
