## Try removing each edge

Go through the edges from last to first. For each one, remove it and check whether what remains is a rooted tree: every node except one has exactly one parent, there is exactly one root, and every node can be reached from that root. The first edge whose removal gives a tree is the answer, because it is the last such edge in the list.

Each check takes linear time, and there are `n` edges to try, so this is O(n^2) time with O(n) space. With `n` at most 1,000 that is about a million steps, which is fast enough at the stated limits.

## Fix the second parent, then look for a loop

Read the edges once and remember the first parent of each node. If a node already has a parent when a new edge arrives, the node has two parents. Keep both of its edges: the earlier one and the later one.

Now read the edges again with union-find, skipping the later edge of that node. If the other edges form a loop, the loop must go through the earlier edge, so the answer is the earlier edge. If there is no loop, the answer is the later edge.

If no node had two parents, skip nothing. The first edge that joins two nodes already in the same group closes a loop, and that is the last loop edge in the list, so it is the answer.

Walk through example three: `edges = [[2,1],[3,1],[2,3]]`. Node 1 gets parent 2 from the first edge. The edge `[3,1]` is a second parent, so it is set aside. The other edges, `[2,1]` and `[2,3]`, join 2, 1 and 3 with no loop. So the answer is the set-aside edge, `[3,1]`.

Each edge is handled a constant number of times with union-find, so this is O(n α(n)) time and O(n) space.
