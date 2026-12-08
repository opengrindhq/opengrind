Given a binary tree of integers and a number `x`, decide whether some node in the tree holds the value `x`.

The tree is given as a list in level order. The first entry is the root. Each level is read from left to right. Each real node's two children take the next two entries after the entries already used, going through the real nodes in list order. A value of -1 marks an empty spot where no node exists, so an empty spot has no children. Trailing -1 entries may be left out.

Return true if some real node holds x, and false otherwise.

## Constraints

- `1 <= tree.length <= 10^5`
- `tree[0]` is a real node, not -1
- `0 <= tree[i] <= 10^4` for every real node
- `-1 <= x <= 10^4`
