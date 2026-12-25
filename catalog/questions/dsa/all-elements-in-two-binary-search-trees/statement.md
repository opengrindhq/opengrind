You are given the roots of two binary search trees, `root1` and `root2`. In a binary search tree, every value in a node's left subtree is smaller than the node's value, and every value in its right subtree is larger. So no value repeats inside one tree.

Return one list of every value in the two trees, sorted from smallest to largest. A value that is in both trees appears twice.

<figure data-figure="question"></figure>

Either tree can be empty. If both are, return an empty list.

## Constraints

- The number of nodes in each tree is between 0 and 5000.
- `-10^5 <= Node.val <= 10^5`
