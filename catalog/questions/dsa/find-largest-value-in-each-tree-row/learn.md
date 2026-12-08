## Pattern

Visit the tree one row at a time, and keep one answer for each row.

## Key insight

Rows are finished in order. Once a row is handled, its children form the next row, so the largest value of each row can be recorded as soon as that row is complete, and nothing needs to be kept afterwards.

## Questions that lead there

1. Which nodes belong to the same row? How could you visit one whole row before the next?
2. For one row, what do you need to report? Does the order of the nodes in that row matter?
3. How do you get the next row from the current one? What do you have to skip when a node has no child?
4. What happens if you keep walking the whole tree again for each row? How many times does each node get visited?
5. What should a row with only negative values report? Where could a starting value of zero go wrong?

## Traps

- **Taking the last node.** The rightmost node of a row is not always the largest. Let them run `last-not-max`.
- **Starting the best at zero.** A row of negative values then reports zero. Let them run `negatives-only`.
- **An empty tree.** There are no rows, so the answer is an empty list. Let them run `empty-tree`.
- **A long chain.** Recursing once per level can run out of stack. Let them run `deep-chain`.

## Prerequisites

- Binary trees: a node, its left and right child, and the root.
- A queue, or a list used in order, for visiting nodes.
