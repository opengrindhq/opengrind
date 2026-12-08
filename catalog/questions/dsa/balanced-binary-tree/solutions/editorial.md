## Bottom-up heights

Checking every node means knowing, for each node, the heights of its two subtrees. The cheapest way is to compute each height once, from the bottom up, and reuse it at the parent.

Visit the nodes so that every child comes before its parent. A simple way is to list the nodes top-down, then walk that list in reverse. For each node, look up the heights its children reported, with an empty child counting as zero. If the two heights differ by more than one, the tree is unbalanced, so return `false`. Otherwise store this node's height, which is one more than the taller child. If every node passes, return `true`.

Take the tree `4, 2, 7, 1, 3` (4 at the root, 2 and 7 under it, 1 and 3 under 2). Walking the nodes from the bottom:

| Node | Left height | Right height | Difference | Balanced? | Height reported |
|---|---|---|---|---|---|
| 1 | 0 | 0 | 0 | yes | 1 |
| 3 | 0 | 0 | 0 | yes | 1 |
| 2 | 1 | 1 | 0 | yes | 2 |
| 7 | 0 | 0 | 0 | yes | 1 |
| 4 | 2 | 1 | 1 | yes | 3 |

Every node passes, so the answer is `true`.

Each node is visited once and does constant work, so the time is O(n). The space is O(n) for the list of nodes and the stored heights.
