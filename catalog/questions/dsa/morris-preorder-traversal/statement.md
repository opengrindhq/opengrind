You are given the `root` of a binary tree. Each node holds an integer, and has up to two children: a left one and a right one. Values can repeat.

Return the values of all the nodes in preorder. For every node, that means:

1. first, the node itself;
2. then, everything in its left subtree;
3. last, everything in its right subtree.

The same order holds inside each subtree.

<figure data-figure="question"></figure>

Use O(1) extra space, not counting the output list. That rules out recursion and an explicit stack. You may change the links between nodes while you work, but restore them before you return.

## Constraints

- `1 <= number of nodes <= 100`
- `-100 <= Node.val <= 100`
