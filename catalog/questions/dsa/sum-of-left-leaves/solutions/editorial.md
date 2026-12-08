## Walk with a side flag

Walk the tree with a stack. Each entry holds a node and a flag that says whether the node is the left child of its parent. The root has no parent, so its flag is off.

For each node you pop:

- If it has children, push them. The left child gets the flag on, and the right child gets it off.
- If it has no children and its flag is on, it is a left leaf. Add its value to the total.

The flag can't be read from the node itself, since a node doesn't know its parent. That is why it travels on the stack. Every node is visited once, so the work is O(n) time. The stack holds at most one pending sibling per level, so the extra space is O(h), where h is the tree's height.

The walk uses a loop, not recursion, so a tree a thousand nodes deep is safe.

Walkthrough on `[1, 2, 3, 4, 5]`, the tree where 2 has children 4 and 5, and 1 has 3 on its right:

| Pop | Node | Left? | Leaf? | Action | Total |
|---|---|---|---|---|---|
| 1 | 1 | no | no | push 2 (left), 3 (right) | 0 |
| 2 | 3 | no | yes | not a left leaf | 0 |
| 3 | 2 | yes | no | push 4 (left), 5 (right) | 0 |
| 4 | 5 | no | yes | not a left leaf | 0 |
| 5 | 4 | yes | yes | add 4 | 4 |

The answer is 4.
