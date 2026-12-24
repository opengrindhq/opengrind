In a binary search tree, every value in a node's left subtree is smaller than that node's value, and every value in its right subtree is larger.

You get the root of such a tree and an integer `val`. Find the node whose value is `val`. Return that node with everything below it, just as it sits in the tree.

If no node holds `val`, return `null`. The tests show this as an empty list, `[]`.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and `5000` nodes.
- `1 <= Node.val <= 10^7`, and no two nodes share a value.
- `1 <= val <= 10^7`
