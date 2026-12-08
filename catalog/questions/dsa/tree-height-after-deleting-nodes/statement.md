You are given a rooted tree with `n` nodes labelled 0 to `n - 1`. Node 0 is the root. `parent[i]` is the parent of node `i`, and `parent[0]` is `-1`. Labels are arbitrary, so a parent can have a larger label than its child.

You are also given `deleted`, a list of nodes to remove. When a node is deleted, its children that are still there move up to its parent, so they stay in the tree under the nearest node that is not deleted. The root is never deleted, and the order of the deletions does not change the result.

Return the height of the tree that is left. Height counts nodes on the longest path from the root down to a leaf, so a tree with only the root has height 1.

## Constraints

- `1 <= parent.length <= 10^5`
- `parent[0]` is `-1`, and every other `parent[i]` is a valid node so that the parents form a tree with no cycles
- `deleted` has distinct values, each from 1 to `parent.length - 1`; it may be empty
