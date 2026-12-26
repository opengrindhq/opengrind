You are given the `root` of a binary tree. Each node holds an integer, and has up to two children: a left one and a right one. Either can be missing. Values can repeat.

Return the values of all the nodes in inorder. For every node, that means:

1. first, everything in its left subtree;
2. then, the node itself;
3. last, everything in its right subtree.

The same order holds inside each subtree.

Use only O(1) extra space, not counting the list you return. Recursion and an explicit stack are not allowed. You may change the links between nodes while you work, but restore them before you return.

<figure data-figure="question"></figure>

## Constraints

- `1 <= number of nodes <= 100`
- `-100 <= Node.val <= 100`
