## Check each node's path back to node 0

In a tree there is exactly one path from node 0 to every other node. A node can be reached exactly when no blocked node lies on that path, including the node itself.

So first find every node's parent with one search from node 0. Then, for each node, climb its parent links back to node 0 and check each node on the way. Count the nodes whose path is clear.

This is correct, but a long chain is slow. If the tree is a path of 100,000 nodes, the climbs add up to about five billion steps. It is only worth using on shallow trees.

## Search outward from node 0

Mark the blocked nodes first. Then start at node 0 and visit its neighbours. A neighbour is only visited if it is neither blocked nor already seen. Each node is pushed at most once, and the number of nodes visited is the answer.

Take the tree from the first example: nodes 0 to 5 with edges `0-1`, `1-2`, `1-3`, `0-4`, `4-5`, and node 3 blocked. Start at 0. Its neighbours 1 and 4 are clear, so they are pushed. Node 1 leads to node 2, which is clear and is pushed, while node 3 is blocked and is never pushed. Node 4 leads to node 5, which is pushed too. Whatever order the search takes, it reaches 0, 1, 2, 4 and 5. That makes 5.

Cost: building the adjacency lists takes O(n), and the search touches each edge a constant number of times. The total is O(n) time and space. Blocking is a lookup, so the restricted list costs O(n) to mark.
