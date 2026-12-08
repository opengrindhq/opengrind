## Pattern

Splitting one list into two chains that jump over each other, then joining them back at the end.

## Key insight

Each node only has to point past the next node of the other group. The two chains never need to be stored in arrays. One join at the end completes the list.

## Questions that lead there

1. In the answer, which nodes come first, and which come after them? Which links would change?
2. Could you walk the list once and keep two groups of nodes, one for each parity of position?
3. If the odd chain links past an even node, what does the even chain need next?
4. When the walk ends, which two nodes need to be connected?
5. What does the code have to check so it doesn't follow a missing link on an odd-length list?

## Traps

- **Dropping the even chain.** Ask where the even nodes are after the walk. Let them run `trap-join`.
- **Grouping by value.** Ask whether a node's value decides its position in the answer. Let them run `trap-value-parity`.

## Prerequisites

- Walking and relinking a singly linked list safely.
- Keeping track of the head of a chain.
- Reasoning about which links must be saved before they change.
