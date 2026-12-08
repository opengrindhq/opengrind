## Split at the largest value

Follow the rules as written. Find the largest value in the list, make it a node, and build its left side from the values before it and its right side from the values after it, in the same way. An empty side gives no node.

Each step scans its slice for the largest value. On a list that only rises, every step removes just one value, so the scans add up to about n²/2. That is O(n²) time, and O(n) space for the tree (and for the pending slices). At 1000 values that is at most about half a million comparisons, so it is fast enough for these limits.

## Monotonic stack

Keep a stack of nodes, with the largest at the bottom and the smallest on top. Each stack node is still waiting for a parent on its right.

For a new value, pop every node smaller than it. The last node popped is the largest of those, so it is the new node's left child. The new node then goes on top of the stack, and it becomes the right child of the node that is left below it.

Take `nums = [4, 9, 1, 7]`. Push 4. Then 9 arrives: it pops 4, which becomes 9's left child, and 9 is alone on the stack. Then 1 arrives: 9 is bigger, so 1 becomes 9's right child. Then 7 arrives: it pops 1, which becomes 7's left child, and 7 becomes 9's right child. The bottom of the stack, 9, is the root.

Each value is pushed once and popped at most once, so the pass takes O(n) time and O(n) space.
