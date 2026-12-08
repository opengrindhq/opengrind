## Mark the ancestors of p, then climb from q

First, record every node's parent. One walk down the tree, with a stack, is enough. Each child is stored with the node above it.

Now climb from p to the root, and mark every node you pass, p included. Those marked nodes are exactly the ancestors of p, and p counts as its own ancestor.

Last, climb from q. Stop at the first node that is marked. That node is an ancestor of p, and it is the first such node on q's way up, so it is the lowest one that is also an ancestor of q. The root is always marked, so the climb always stops.

This takes O(n) time to walk the tree and O(n) space for the parent records and the marks. It uses a stack instead of recursion, so a tree that is a single chain of 100,000 nodes does not run out of stack.

## A walk-through

Take the tree 8, 4, 12, 2, 6, 10, 14, with p = 2 and q = 14. The parent records say 4's parent is 8, 2's parent is 4, 12's parent is 8, and 14's parent is 12.

Climbing from p marks 2, 4 and 8. Climbing from q visits 14, which is not marked, then 12, which is not marked, then 8, which is marked. The answer is 8, the root.
