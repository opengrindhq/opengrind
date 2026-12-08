## Pattern

Walk to a position in a linked list, then splice a new node in and fix the pointers in both directions.

## Key insight

A node placed between two neighbours changes four pointers: its own prev and next, the left neighbour's next, and the right neighbour's prev. A doubly linked list needs the back pointer fixed too, and missing it is the usual bug.

## Questions that lead there

1. After the insert, which nodes should point at the new node?
2. Which two pointers of the new node must be set?
3. If you change the left neighbour's next, what must change on the right neighbour?
4. What happens at position 0, where there is no left neighbour?
5. When the head changes, which node does the function have to return?

## Traps

- **Forgetting the back pointer.** Ask: "If you walk backward from the last node, do you see every node?" Let them run `middle-trap`.
- **Keeping the old head.** Ask: "After inserting at the front, who is the first node?" Let them run `front-trap`.
- **Counting positions from 1.** Ask: "Is position 0 the first node or the second?" Let them run `single-front`.

## Prerequisites

- Traversing a singly linked list node by node.
- Pointers that link in both directions, and how an insert changes them.
