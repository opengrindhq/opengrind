## Visit every node and compare it with the root

The tree is uni-valued exactly when every node holds the same value as the root. So take the root's value as the target, then visit every node.

Use a stack of nodes still to visit. Pop a node and compare its value with the target. If it differs, the answer is `false` and we can stop. Otherwise push its left and right children, if they exist, and carry on. When the stack is empty, every node matched, so the answer is `true`.

Only real nodes go on the stack, so there is never a missing node to read.

Walk through the example `[3, 3, 4]`, where the root holds 3:

| Node popped | Value | Matches 3? | Action |
|---|---|---|---|
| root | 3 | yes | push left (3) and right (4) |
| right child | 4 | no | return `false` |

The right child holds 4, so the answer is `false`.

Each node is visited once, so the time is O(n). The stack holds at most the current path plus one waiting sibling per level, so the space is O(h) for a tree of height h. That is O(n) in the worst case, for a very tall tree.

Two shortcuts look right but are not. Comparing only the root's children misses values further down. Following only the left side misses the right side.
