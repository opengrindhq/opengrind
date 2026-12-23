In a binary search tree, every value in a node's left subtree is smaller than that node's value, and every value in its right subtree is larger.

You get the root of such a tree and two integers, `low` and `high`. Add up every node value from `low` to `high`, both ends included, and return the total. If no value is in that range, return 0.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and `2 * 10^4` nodes.
- `1 <= Node.val <= 10^5`, and no two nodes share a value.
- `1 <= low <= high <= 10^5`
