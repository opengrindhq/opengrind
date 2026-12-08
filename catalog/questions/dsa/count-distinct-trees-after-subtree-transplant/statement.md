Two rooted trees are given as parent arrays. Tree 1 is `first_parent` and tree 2 is `second_parent`. Entry `i` holds the index of node `i`'s parent, and the root's entry is `-1`. Nodes are numbered from 0.

Pick any node `U` of tree 2 and lift out its branch: `U` together with all of its descendants. Pick any leaf `L` of tree 1, meaning a node with no children, and hang that branch onto `L` as one new child. A tree with a single node has that node as its only leaf.

Across every such pick of `U` and `L`, count how many distinct rooted shapes can arise. Two trees have the same shape when one can be made from the other by permuting children at any nodes. Return that count.

## Constraints

- `1 <= first_parent.length <= 60`
- `1 <= second_parent.length <= 60`
- In each array exactly one entry is `-1`, and following parents from any node reaches that root.