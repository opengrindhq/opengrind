A tree has `n` nodes, numbered from 0 to `n - 1`. Each node may have any number of children. Node 0 is the root.

`parents[i]` is the number of the parent of node `i`. The root has `parents[0] = -1`. A parent always has a smaller number than its children, so `parents[i]` is less than `i` for every other node.

Given `parents` and a node number `target`, count the nodes on the path from the root down to `target`. Count both the root and `target` itself.

Return that count.

## Constraints

- `1 <= parents.length <= 100000`
- `parents[0] = -1`, and for every `i` from 1 to `parents.length - 1`, `0 <= parents[i] < i`
- `0 <= target < parents.length`
