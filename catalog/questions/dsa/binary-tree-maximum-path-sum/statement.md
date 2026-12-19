You are given the root of a binary tree. Each node holds an integer, which may be negative. The tree is given as a level-order list, with `null` for a missing child.

A path is a run of nodes where each one is joined to the next by an edge between a parent and its child. It visits no node twice. It can start and end at any node, and it does not have to pass through the root. A single node is a path.

A path's score is the total of its nodes' values. Return the largest score that any path can have.

The picture below shows the second example. Its best path is 4, −3, 5, 6, which scores 12.

<figure data-figure="question"></figure>

## Constraints

- `1 <= number of nodes <= 3 * 10^4`
- `-1000 <= node value <= 1000`
