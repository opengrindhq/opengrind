## Collect every value, then scan

Walk the whole tree, collecting every value into a list. Then look through the list for the smallest value that is at least the key. This is correct, because the answer is one of the values in the tree.

It throws away what the tree is for. Every value is looked at, so the cost is O(N) time and O(N) space, whatever the shape of the tree.

## Walk down from the root, keeping the best candidate

A binary search tree tells you which way to go. Start at the root and look at each node in turn.

If the node is at least the key, it is a candidate. Remember it, and go left. Any smaller candidate has to sit on the left, because everything on the right is larger than this node. If the node is smaller than the key, go right. Everything on the left is smaller still, so none of it can be the answer.

Take the tree `8, 4, 12, 2, 6, 10, 14` with key 5. At 8, the value is at least 5, so remember 8 and go left. At 4, the value is too small, so go right. At 6, the value is at least 5, so remember 6 and go left. There is no left child, so the walk ends. The answer is 6.

The walk follows one path from the root down, so the cost is O(H) time, where H is the height. For a balanced tree that is about log N. For a chain it is N, the same as the scan. The space is O(1).
