You are given a binary tree as a list `nodes`. Replace the value of every node with its depth. The root has depth 0, its children have depth 1, their children have depth 2, and so on. Return the new list.

The tree is stored like this:

- Entry 0 is the root. Call every entry after it a slot.
- Each node owns two slots: its left child, then its right child.
- The pairs of slots follow the nodes in list order. The root owns slots 1 and 2, the next node in the list owns slots 3 and 4, and so on.
- A missing child is written as `-1`. It is not a node, so it owns no slots.
- A tree with only a root may come as that one entry, with no slots.

The list you return has the same length. Every node's value becomes its depth, and every `-1` stays where it is.

<figure data-figure="question"></figure>

## Constraints

- `1 <= number of nodes <= 100000`
- `1 <= nodes.length <= 200001`
- `nodes.length` is `1 + 2 * (number of nodes)`, or `1` for a root on its own.
- `0 <= nodes[i] <= 10000` for every node. Values can repeat.
