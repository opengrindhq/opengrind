A binary search tree has `n` nodes, numbered from `0` to `n - 1`. Every value is different. For every node, all values in its left subtree are smaller and all values in its right subtree are bigger.

Each node knows its value, its two children and its parent. They are given as four arrays: `val[i]` is node `i`'s value, `left[i]` and `right[i]` are the numbers of its children, and `parent[i]` is the number of its parent. A missing child, and the root's parent, is `-1`.

You don't get the root. You get one node, `node`. Return the number of the node holding the next larger value in the tree: the node that comes right after `node` in sorted order. If `node` holds the largest value, return `-1`.

Work from `node` along its links. The tests check only the number you return.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of each array.
- `-2^31 <= val[i] <= 2^31 - 1`, and all values are different.
- The links form one valid binary search tree, and `left`, `right` and `parent` agree with each other.
- Node numbers are in no particular order: they say nothing about where a node sits or what it holds.
- `0 <= node < n`.
