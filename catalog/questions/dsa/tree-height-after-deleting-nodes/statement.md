You are given a rooted tree with `n` nodes, labelled 0 to `n - 1`. Node 0 is the root. `parent[i]` is the parent of node `i`, and `parent[0]` is `-1`. A parent can have a larger label than its child.

You are also given `deleted`, a list of nodes to remove. When a node is deleted, its children move up to its parent. So every node that stays ends up under its nearest ancestor that is not deleted. The root is never deleted, and the order of the deletions doesn't matter.

<figure data-figure="question"></figure>

Return the height of the tree that is left: the number of nodes on the longest path from the root down to a leaf. A tree with only the root has height 1.

## Constraints

- `1 <= parent.length <= 10^5`
- `parent[0]` is `-1`. Every other `parent[i]` is a node, and together the parents form one tree.
- The values in `deleted` are distinct, each from 1 to `parent.length - 1`. The list may be empty.
