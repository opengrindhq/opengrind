## Carry the leftover down

Start at the root with the target minus the root's value. That number is what the rest of the path still has to add up to. Every time the walk steps to a child, subtract the child's value from the leftover it carries.

When the walk reaches a leaf, the question is simple: is the leftover exactly zero? If so, the path from the root to that leaf adds up to the target. A node that still has children is not an answer, so the walk keeps going.

Take the tree `[2, 3, 4, 1, null, null, 6]` with target 12. The root starts with leftover 10. Its children get 7 (node 3) and 6 (node 4). Node 3 has a child 1, which is a leaf with leftover 7 - 1 = 6, not zero. Node 4 has a child 6, which gives leftover 0 at a leaf: the path 2, 4, 6 works.

The walk visits each node once: O(n) time. The explicit stack holds at most the nodes along one branch and their siblings, so O(n) space in the worst case. Using a stack instead of recursion means a chain of 5000 nodes cannot run out of call frames.
