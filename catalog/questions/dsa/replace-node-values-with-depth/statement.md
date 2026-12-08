You are given a binary tree as a flat list in level order. Replace the value of every node with its depth: the root has depth 0, its children depth 1, their children depth 2, and so on. Return the same tree in the same form, with the new values.

The list is read like this. The first entry is the root. After it come child slots, two for each real node: a left slot, then a right slot. The real nodes are taken in the order they appear in the list. Counting entries from 0, the root owns entries 1 and 2, the next real node in the list owns entries 3 and 4, the one after that owns entries 5 and 6, and so on. A slot holds the child's value, or -1 when that child is missing, and a missing child gets no slots of its own. So the list has one entry for the root and two for each real node.

Return a list of the same length, with each real node's value replaced by its depth. Keep every -1 where it is.

## Constraints

- `1 <= nodes.length <= 200001`
- `nodes.length` is odd, and equals `1 + 2 * (number of real nodes)`
- `0 <= nodes[i] <= 10000` for every real node; `-1` is never a value
- At most 100000 real nodes
