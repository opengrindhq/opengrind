In an n-ary tree, a node can have any number of children, kept in order from left to right.

You are given the root of an n-ary tree. Return the values of its nodes in preorder. A node's value comes before everything below it. Its children follow from left to right, and everything below one child is listed before the next child.

Values may repeat, and every node is listed. For an empty tree, return an empty list.

The picture below shows the tree of the fourth example.

<figure data-figure="question"></figure>

The tests write a tree as a list with one entry for each node, the root first. Each entry is `[value, children]`, where `children` gives the positions of its children in that list. An empty list is an empty tree.

Follow-up: can you write it without recursion?

## Constraints

- `0 <= number of nodes <= 10^4`
- `0 <= Node.val <= 10^4`
- The longest path down from the root has at most `1000` links.
