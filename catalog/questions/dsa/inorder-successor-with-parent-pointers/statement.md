A binary search tree has `n` nodes, numbered from `0` to `n - 1`. All values are different. For every node, the values in its left subtree are smaller, and the values in its right subtree are bigger.

The tree is given as four arrays:

- `val[i]` is the value of node `i`.
- `left[i]` and `right[i]` are the numbers of its children.
- `parent[i]` is the number of its parent.

A `-1` means there is no such node: a missing child, or the root's parent.

You are also given `node`, the number of one node. You are not told which node is the root. Return the number of the node that holds the next larger value: the smallest value in the tree that is bigger than `val[node]`. If `node` holds the largest value, return `-1`.

The picture shows the tree of the first example, with each node's value and number. The shaded one is `node`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of each array.
- `-2^31 <= val[i] <= 2^31 - 1`, and all values are different.
- The arrays describe one valid binary search tree, and `left`, `right` and `parent` agree with each other.
- The node numbers are in no particular order.
- `0 <= node < n`.
