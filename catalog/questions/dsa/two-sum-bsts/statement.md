You get the roots of two binary search trees, `root1` and `root2`, and an integer `target`. In each tree, every value in a node's left subtree is smaller than that node's value, and every value in its right subtree is larger.

Return `true` if one value from the first tree and one value from the second tree add up to `target`. Otherwise return `false`.

Two values from the same tree don't count. The values in one tree are all different, but a value can be in both trees. Then you may use it once from each.

<figure data-figure="question"></figure>

## Constraints

- Each tree has between 1 and 5000 nodes.
- `-10^9 <= value <= 10^9` for every node.
- `-10^9 <= target <= 10^9`
