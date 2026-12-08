You are given the root of an n-ary tree: each node can have any number of children. Return the values of its nodes in preorder. A node's value comes before the values of its children, and each child's subtree is listed in full, from left to right.

The tree comes in as a list of nodes. Each node is written as its value and the positions of its children in that list. Position 0 is the root. An empty list is an empty tree.

Follow-up: can you write it without recursion?

## Constraints

- `0 <= number of nodes <= 10^4`
- `0 <= Node.val <= 10^4`
- The height of the tree is at most `1000`
