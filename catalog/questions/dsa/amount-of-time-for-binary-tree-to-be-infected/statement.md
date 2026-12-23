You are given the root of a binary tree and an integer `start`. Every node holds a different value, and one of them holds `start`.

At minute 0, only the node holding `start` is infected. In each minute after that, the infection spreads from every infected node to its healthy neighbours. A node's neighbours are its parent and its children.

<figure data-figure="question"></figure>

Return the minute at which the last node is infected. If the tree has only one node, that is 0.

## Constraints

- `1 <= number of nodes <= 100,000`
- `1 <= Node.val <= 100,000`, and every value is different.
- `start` is the value of a node in the tree.
