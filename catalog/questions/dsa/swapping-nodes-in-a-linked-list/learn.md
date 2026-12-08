## Pattern

Two cursors walk one list at a fixed gap, so one of them lands on a position counted from the end.

## Key insight

A linked list has no way to count back from the tail. If one cursor is kept k - 1 nodes ahead of another, then when the front cursor reaches the last node, the back cursor is at the k-th node from the end.

## Questions that lead there

1. How would you find the k-th node from the end if you could only walk forward once?
2. If you knew the length n, which index from the head is the node k from the end?
3. What happens to the gap between two cursors as they walk together?
4. Where is the back cursor when the front cursor reaches the last node?
5. Why does swapping values avoid having to relink nodes?

## Traps

- **Counting one step too far.** Ask which node is k from the end when k is 1. Let them run `trap-second-from-end`.
- **Stopping one node early or late.** Ask what the front cursor's next pointer is at the end. Let them run `middle-node`.
- **Equal values.** When the two nodes hold the same value, the list does not change. Let them run `all-equal`.

## Prerequisites

- Walking a linked list node by node, and stopping at the end.
- Moving two cursors together at a fixed gap.
