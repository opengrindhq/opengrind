## Walk, carrying the depth

Every node sits at one depth, fixed by the path from the root to it. Walk the tree with a stack, and store each node together with its depth. The root starts at depth 1, because it is one node on its own path. Each child is one deeper than its parent.

Each pop reads the node's depth and keeps the largest one seen. Then the children go on the stack, one level deeper. When the stack is empty, every node has been visited, so the largest depth is the answer.

On the first example, root `3` starts at depth 1. Its children `5`, `2` and `6` are at depth 2. The node `8` under `5` and the nodes `4` and `7` under `6` are at depth 3, which is the deepest, so the answer is 3.

Each node is pushed and popped once, so the time is O(n). The stack holds at most every node in the worst case, so the space is O(n). An empty tree returns 0 straight away.
