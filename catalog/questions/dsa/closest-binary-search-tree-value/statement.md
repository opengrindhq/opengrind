A tree is given through its top node, `root`, and an integer `target` is given with it. Every node holds one integer. The tree is ordered: the values in a node's left branch are smaller than the node, and the values in its right branch are larger.

Find the stored value that is nearest to `target`, where distance is the absolute difference. If two stored values are equally near, return the smaller one.

## Constraints

- The number of nodes in the tree is between 1 and 10^4.
- `0 <= Node.val <= 10^9`
- `-10^9 <= target <= 10^9`
