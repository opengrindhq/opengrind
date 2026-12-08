## Relink during one in-order walk

A search tree read left, node, right gives its values from smallest to largest. So the walk itself gives the order of the new chain. Keep the walk with an explicit stack. Each node is reached only after its left subtree is done, so its left pointer can be cleared at that moment. Then point the previous node's right pointer at it, and remember it as the previous node. Its right subtree is still ahead on the walk, so its right pointer is read before anything overwrites it.

A dummy node in front of the chain makes the first link easy to write.

Take the tree `[4, 2, 6, 1, 3, 5, 7]`. The walk reaches 1, 2, 3, 4, 5, 6, 7 in that order. Each step links the previous node to the right, so the chain is 1, 2, 3, 4, 5, 6, 7, with no left children.

Time is O(n): every node is pushed and popped once. Space is O(h), the height of the tree, for the stack. With at most 100 nodes this is tiny.

## Collect, then relink

The walk can write each node into a list first. The list then gives the order, and a second pass clears each left pointer and links the nodes in turn. It is also O(n) time, but it uses O(n) extra space for the list. It is easier to check by eye, which makes it a good first version.
