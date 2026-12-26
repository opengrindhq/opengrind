You are given the root of an n-ary tree. Each node holds an integer and an ordered list of any number of children. Values can repeat.

Return the values of all the nodes in postorder. For every node, that means:

1. first, everything below it, one child's subtree at a time, in the order the children are stored;
2. last, the node itself.

The same order holds inside each subtree. An empty tree gives an empty list.

<figure data-figure="question"></figure>

## Constraints

- The number of nodes is between `0` and `10^4`.
- `0 <= Node.val <= 10^4`
- The tree has at most `1000` levels.
