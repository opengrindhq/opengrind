## Pattern

A search tree with a target value. Follow one path from the root, and use the ordering to skip the other side.

## Key insight

The ordering tells you which way the target lies at every node, so you never need to visit the far side. The closest stored value lies on the search path, so keeping the best one seen along that path is enough.

## Questions that lead there

1. At one node, which side of the tree can hold values near the target? Can the other side hold any?
2. If you follow the path toward the target, which nodes do you pass?
3. Are the closest values all on that path, or could one hide somewhere else?
4. At the end of the path, is the node you reached always the closest one you saw?
5. If two stored values are equally close, which one does the statement want?
6. What is the work per step, and how many steps does a chain of 10,000 nodes take?

## Traps

- **Returning the last node reached** (`last-node-trap`). Ask: "Is the last node always the closest? Check the earlier ones."
- **Keeping the larger value on a tie** (`tie-smaller-wins`). Ask which of two equally close values the statement wants.
- **Single node** (`single-node-above`). A tree with one node always answers with that node.
- **Recursion on a chain.** A tree of 10,000 nodes in a line goes 10,000 levels deep. Ask whether a loop would be safer (`right-chain-large`).

## Prerequisites

- Binary search tree ordering: smaller values to the left, larger to the right.
- Following a path down a tree with one pointer.
- Absolute difference between two numbers.
