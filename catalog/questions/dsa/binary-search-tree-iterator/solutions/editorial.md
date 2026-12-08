## Collect every value up front

Walk the whole tree in order (left subtree, node, right subtree) when the iterator is built, and keep the values in a list. In a binary search tree, in-order order is ascending order, so the list is already sorted. `next` returns the next entry, and `has_next` checks whether any entries are left.

This works, but the list holds every value at once. Building it takes O(n) time and O(n) space, which breaks the O(h) memory bound in the statement.

## Walk on demand with a stack

An in-order walk goes down the left side to the smallest value, returns it, then walks the right subtree of that node in the same way. The iterator only needs to remember the nodes on that path that are still waiting.

On construction, push the root and each left child down to the smallest value. Each `next` pops the top node, which is the next value in order, and then pushes the left path of that node's right child, because those values come next. `has_next` checks whether anything is waiting.

Walk through the first example, the tree `[10, 5, 15, 2, 7, null, 20]`:

| Call | Stack (top last) | Returns |
|---|---|---|
| construct | 10, 5, 2 | |
| next | 10, 5 | 2 |
| next | 10, 7 | 5 |
| has_next | 10, 7 | true |
| next | 10 | 7 |

Each node is pushed once and popped once, so n calls do O(n) work in total, which is O(1) average per call. The stack never holds more than one path from the root, so the extra space is O(h), where h is the height of the tree.
