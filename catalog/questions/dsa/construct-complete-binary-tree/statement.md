Given a list of integers `values`, build a complete binary tree that holds them, and return its root.

The first value is the root. The other values fill the tree level by level from the top, and each level from left to right. Only the last level may be partly filled, and its nodes sit as far left as possible.

<figure data-figure="question"></figure>

Each value gets its own node, even when values repeat.

## Constraints

- `1 <= values.length <= 10^5`
- `-10^9 <= values[i] <= 10^9`
