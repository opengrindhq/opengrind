## Walk both trees together

The clone has the same shape as the original, so every node in the original has exactly one partner in the clone: the node at the same place. Start a walk at both roots at once. Each step holds a pair, a node of the original and its partner in the clone. When the original node in a pair is the target, the clone node in that pair is the answer.

Use a stack of pairs rather than recursion. Pop a pair. If the original node is the target, return the clone node. Otherwise push the pair of left children and the pair of right children, skipping any child that is missing.

On `original = [5, 3, 8, 1, 4, 7, 9]` with the target at position 4 (the node 4):

| Pop (original, clone) | What happens |
|---|---|
| (5, 5) | Not the target. Push (3, 3), then (8, 8). |
| (8, 8) | Not the target. Push (7, 7), then (9, 9). |
| (9, 9) | Leaf, nothing to push. |
| (7, 7) | Leaf, nothing to push. |
| (3, 3) | Not the target. Push (1, 1), then (4, 4). |
| (4, 4) | This is the target. Return the clone node at position 4. |

Each node is visited at most once, so the time is O(n). The stack holds at most one waiting sibling per level, so the space is O(h), where h is the height of the tree. No values are compared, so the method still works if values repeat.
