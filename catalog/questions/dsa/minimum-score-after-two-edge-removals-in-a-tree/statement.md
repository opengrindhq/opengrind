The input is an undirected tree on `n` nodes. The nodes are numbered from `0` up to `n - 1`, and the tree has `n - 1` edges. Node `i` holds the value `nums[i]`. The list `edges` gives each edge as a pair of node labels.

Remove two different edges. That leaves three connected pieces of the tree. Take the bitwise XOR of the values in each piece. The score of this pair of removals is the largest of those three XOR values minus the smallest.

Return the smallest score that any pair of edge removals can give.

## Constraints

- `3 <= n == nums.length <= 1000`
- `1 <= nums[i] <= 10^8`
- `edges.length == n - 1`
- each edge is `[a, b]` with `0 <= a, b < n` and `a != b`
- `edges` forms a valid tree
