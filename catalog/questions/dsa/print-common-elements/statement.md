Two binary search trees are each given as a list in level-order form. Return every integer that appears in both trees, in ascending order, with each value listed once.

Reading a list: the first entry is the root. Take the nodes in the order they are listed. Each node takes the next two entries of the list as its left child and its right child, and `-1` means that child is missing. A missing child has no entries of its own, so only real nodes take the next two entries. Trailing `-1` entries may be left out. A `-1` is never a node value.

## Constraints

- Each tree has at least 1 node and at most 10,000 nodes.
- Each list has at most 20,001 entries.
- Node values are integers from 0 to 10,000, and no value repeats within one tree.
- Both inputs are valid binary search trees.
