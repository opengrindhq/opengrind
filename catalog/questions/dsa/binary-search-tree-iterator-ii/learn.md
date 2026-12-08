## Pattern

Read a tree into a sorted sequence once, then answer every later question by moving a position along it.

## Key insight

The tree's values come out in increasing order when you walk left side first, then the node, then the right side. Store them once. After that, forward and back moves change one index, and has_next and has_prev only compare that index with the ends.

## Questions that lead there

1. If you rebuilt the sorted values on every call, how much work would ten thousand calls cost?
2. In what order does a walk left, node, right visit the values?
3. Where does the position sit before the first call, and what does it mean for a value to lie before it?
4. A node with no right child can still have a larger value after it. Where is that value?
5. Once the values are stored, what is the cost of one step forward and one step back?

## Traps

- Saying a value lies before the first one. Ask: "When the position is on the smallest value, what is to its left?" Let them run `edge-single-node`.
- Looking only at the right child. Ask: "After you return a leaf, can the tree still have a larger value?" Let them run `edge-no-prev-after-first`.
- Walking the tree recursively. Ask: "How deep does your call stack go on a chain of 100,000 nodes?" Let them run `large-deep-chain`.

## Prerequisites

- Binary search tree order, and an in-order walk done with a stack.
- Keeping a position that moves between calls.
