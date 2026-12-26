You are given a binary tree with `N` nodes and an integer `x`. Each node holds one integer. Decide whether three different nodes hold values that add up to `x`.

<figure data-figure="question"></figure>

- The three nodes can be anywhere in the tree. They don't have to be next to each other.
- Each node counts once. Two different nodes may hold the same value.

Return true if three such nodes exist, and false otherwise.

The tree is written as a list in level order: top to bottom, and left to right in each level. A missing child is written as null.

## Constraints

- `3 <= N <= 1000`
- `-10^6 <= value of each node <= 10^6`
- `-3 * 10^6 <= x <= 3 * 10^6`
