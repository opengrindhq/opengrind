## Collect every value, then add

Walk the whole tree, writing down every value. Then add up the values between `low` and `high`, both ends included. This never uses the order of the tree, so it is always correct. It takes O(n) time and O(n) space, because the list holds every value.

## Walk the tree and skip what cannot match

Use a stack of nodes, starting at the root. A node's value is added when it lies in range.

The tree's order decides which children to visit. Every value in the left subtree is below the node, so the left child is worth visiting only when the node's value is above `low`. Every value in the right subtree is above the node, so the right child is worth visiting only when the node's value is below `high`. Skipping those subtrees is safe, and no other node is lost.

This takes O(n) time in the worst case and O(h) space, where h is the height of the tree. A stack is used rather than recursion, so a long, skewed tree cannot overflow the call stack.

Take the tree 12, 8, 20, 4, 10, 16, 25 with the range 10 to 20. The root 12 is in range, so it is added, and both children are visited. The node 8 is below the range, but its right child 10 can still be in range, so 8 is visited and its left child 4 is skipped. Under 20, the node 25 is skipped because 20 is not below high. The values 12, 20, 16 and 10 add up to 58.
