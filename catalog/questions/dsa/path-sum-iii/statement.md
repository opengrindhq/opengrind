A binary tree has a value in every node. Given its `root` and a number `target_sum`, count the downward paths whose node values add up to `target_sum`.

A downward path goes from a node to a node below it, following child links. It may start and end at any nodes, not only at the root or at leaves. Two paths count as different if they use different nodes.

## Constraints

- The number of nodes is in the range `[0, 1000]`.
- `-10^9 <= node value <= 10^9`
- `-1000 <= target_sum <= 1000`
