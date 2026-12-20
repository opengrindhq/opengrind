You are given the roots of two binary trees, `p` and `q`. Each node holds an integer.

Return `true` if the two trees are the same, and `false` if not. They are the same when they have nodes in exactly the same places, and each pair of nodes in the same place holds the same value. A place is found by the same turns from the top, left or right, in both trees.

<figure data-figure="question"></figure>

Each tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. Trailing `null` entries are left out. So `[2, null, 4]` is a node 2 with no left child and a right child 4. An empty tree is `[]`, and two empty trees are the same. Values may repeat.

## Constraints

- Each tree has between `0` and `100` nodes.
- `-10^4 <= Node.val <= 10^4`
