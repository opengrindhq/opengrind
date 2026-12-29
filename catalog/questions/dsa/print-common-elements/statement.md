You are given two binary search trees, `tree1` and `tree2`, each as a list in level-order form. Return every integer that appears in both trees, in ascending order. If the trees share nothing, return an empty list.

The first entry of a list is the root. Then each node, in the order the nodes are listed, takes the next two unused entries as its left child and its right child. An entry of `-1` means that child is missing. A missing child takes no entries of its own. When the list has run out, any children still to be read are missing.

<figure data-figure="question"></figure>

## Constraints

- Each tree has at least 1 node and at most 10,000 nodes.
- Each list has at most 20,001 entries.
- Node values are integers from 0 to 10,000, and no value repeats within one tree.
- Both inputs are valid binary search trees: every value on a node's left is smaller than the node, and every value on its right is larger.
