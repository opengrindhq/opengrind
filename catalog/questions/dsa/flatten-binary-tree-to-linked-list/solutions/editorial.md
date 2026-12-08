## Write the pre-order list, then relink

Walk the tree in pre-order: a node, then its left subtree, then its right subtree. Push the right child before the left, so the left is read first. Write each node into a list in the order it is read.

Then go down the list. Each node gets its left child cleared, and its right child set to the next node. The list holds all n nodes, so the time is O(n) and the extra space is O(n).

## Splice the left part into the right slot

Start at the root and keep one pointer. If the node has no left child, move to its right child. If it has one, find the rightmost node of the left subtree. In the finished chain, that node is the last one before the old right subtree, so hang the old right subtree from it. Then move the left subtree into the right slot and clear the left child. Move to the right child and repeat.

Every node is handled once on the walk down. A node is passed over by the search for a rightmost node only once, because the searches for different nodes run along different parts of the tree. So the time is O(n). Only the current pointer and one search pointer are kept, so the extra space is O(1).

Walk through `[4, 1, 6, null, 2, 5]`, the first example. The pre-order sequence is 4, 1, 2, 6, 5. At node 4, the left subtree is 1 with right child 2. The rightmost node there is 2, so the old right subtree (6, with left child 5) hangs from 2. Node 4 then points right to 1. Moving on, node 6 has the left child 5. That child moves into 6's right slot, which leaves the chain 4, 1, 2, 6, 5.
