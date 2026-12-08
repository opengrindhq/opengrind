## Build a mirror copy

Build a copy of the tree in which every node's left and right children are swapped. The tree is symmetric exactly when it equals this copy. Building the copy and comparing the two trees each take O(n) time, and the copy takes O(n) extra space.

## Compare the pairs

Ignore the root and look at its two children. They must hold the same value. Then the left child of the left side must match the right child of the right side, and the right child of the left side must match the left child of the right side. Each check is a pair of nodes, and each pair splits into two more pairs, one outside and one inside.

This visits each node once, so it takes O(n) time. The space is the recursion stack, O(h), where h is the height of the tree. Nothing is copied.

Take `root = [6, 4, 4, 5, 8, 8, 5]`. The pairs compared are:

| Pair compared | Values | Result |
|---|---|---|
| root's left and right children | 4 and 4 | same, go on |
| outer pair: left's left and right's right | 5 and 5 | same, go on |
| inner pair: left's right and right's left | 8 and 8 | same, go on |
| leaves under the 5s and 8s | none | same, go on |

Every pair matches, so the tree is symmetric.

The mirror copy is correct, and easy to explain. Give the pair comparison in the interview, because it needs no copy and it is the same check written directly.
