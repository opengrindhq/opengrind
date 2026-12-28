A rooted tree has `n` nodes, and each node has a different value. A node can have any number of children, up to 10. You get the whole tree as one flat list, `encoded`.

The list holds one entry for each node, one after another. An entry is the node's value, then how many children it has, then the values of those children. The entries come in any order, so the root's entry can be anywhere.

The picture below cuts the first example into its entries and draws the tree they describe.

<figure data-figure="question"></figure>

Return the value of the root: the one node that no other node lists as a child.

## Constraints

- `1 <= n <= 10^4`
- Every node value is different, with `1 <= value <= 10^4`
- Each node has at most 10 children
- The list always describes one valid tree with exactly one root
