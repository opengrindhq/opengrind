## Try every node as the answer

For each node, check whether both targets lie somewhere in its subtree. Every node that passes is an ancestor of the answer, so the deepest node that passes is the answer. This is correct. But each check searches a whole subtree. On a chain of 100,000 nodes the subtrees shrink by one node at a time, so the checks add up to at most about n²/2 steps, which is billions. A search stops early once it finds its target, so the real count is lower. O(n²) time in the worst case, O(n) space for the stack.

## Walk down from the root

In a binary search tree the values choose the way. Start at the root. If both targets are smaller than the current node, the answer lies in the left subtree. If both are larger, it lies in the right subtree. Otherwise the current node is the first point where the two paths part, or one target is the node itself. That node is the answer.

Take example 1, with the tree 50, 30, 80, 20, 40, 70, 90, and the targets 20 and 45. At 50, both targets are smaller, so go left to 30. At 30, the target 20 is smaller and the target 45 is larger, so the paths part here. The answer is 30.

The walk takes one step per level, so it is O(h) time, where h is the height. That is O(log n) on a balanced tree and O(n) on a chain. It uses O(1) space and no recursion.
