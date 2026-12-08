## Search backwards from every node

Take one node `v`. Follow the links backwards from `v`, visiting every node that leads into it, and every node that leads into those, and so on. If the walk finds any node besides `v`, something already reaches `v`, so `v` is not a starting node. If the walk finds nothing, `v` has nothing pointing at it and must be a starting node.

Doing this for all `n` nodes is correct. Each walk can touch every node and link, so the total is O(n · (n + m)) time and O(n) space, where `m` is the number of links. With 100,000 nodes that is far too slow.

## Count the links that point at each node

Keep a count for each node of how many links end there. Reading the links once fills the counts. A node with a count of zero has nothing pointing at it, so it must be a starting node. Every other node has a link into it.

Why are these enough? Walk backwards from any node. Each step goes to a node that points at the one before, and the graph has no loops, so the walk must stop. It stops at a node with a count of zero, which is a starting node. So every node is reached from some node with a count of zero.

Take `n = 4` with links `1 → 0`, `2 → 0`, `3 → 0`. Node 0 has a count of 3. Nodes 1, 2 and 3 each have a count of 0, so the answer is `[1, 2, 3]`. The counting pass reads 3 links and then scans 4 nodes: O(n + m) time, O(n) space.
