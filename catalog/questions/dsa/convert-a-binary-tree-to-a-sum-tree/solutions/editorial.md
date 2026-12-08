## Add up each subtree again

Go down from the root. At each node, walk its left subtree and add up the values, then do the same for its right subtree. The node takes the sum of the two. Then move on to the children, which still hold their original values, and repeat.

This is correct. The top-down order means each subtree is still unchanged when a node reads it. But the same nodes are added again and again: every node is counted once for each ancestor. Time is O(n * h), where `h` is the height, which can reach n for a tree that is a single long branch. Space is O(h) for the recursion.

## Visit children first and pass totals up

Visit the children before the node. Each visit does two things. It sets the node's value to the sum of its two children's subtree totals. It returns the total of the original values in its own subtree, which is the node's original value plus both sides.

Because the children are visited first, each subtree total is worked out once, from the totals below it, and the parent gets those totals as the return values. A leaf has no children, so both sides are 0 and its value becomes 0 with no special case.

Time is O(n), since each node is visited once. Space is O(h) for the recursion.

## Walk through example 1

Take the tree `1, 2, 3, 4, 5, 6, 7`, with 2 over 4 and 5, and 3 over 6 and 7.

Node 4 is a leaf. Its original value is 4, and both sides are 0. It becomes 0, and it returns 4. Node 5 does the same and returns 5. Node 2 receives 4 and 5. It becomes 9, and it returns its original 2 plus 4 plus 5, which is 11. The right side works the same way: node 3 becomes 13 and returns 16.

The root receives 11 and 16. It becomes 27. The leaves 4 to 7 are now 0, so the tree is `27, 9, 13, 0, 0, 0, 0`.
