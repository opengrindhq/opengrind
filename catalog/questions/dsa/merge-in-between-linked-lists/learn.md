## Pattern

Cut a segment out of a linked list by keeping pointers to the nodes on either side, then reconnect the pieces.

## Key insight

Only two links change: the one leaving the node before the gap, and the one leaving the end of list2. The node before the gap and the node after the gap are the two things to hold on to. Count positions from zero, and every other step follows from them.

## Questions that lead there

1. Which node is at position zero? Which node is just before the gap?
2. How many steps from the head reach the node just before position a?
3. Once the gap is cut, what node is left after it, and how do you reach it?
4. Where does list2 start, and where does it end?
5. What does the end of list2 have to point to?

## Traps

- **Forgetting the tail.** Ask what happens to the nodes after the gap. Let them run `tail-kept`.
- **Counting positions from one.** Ask which node is at position two when the head is position zero. Let them run `removal-in-middle`.
- **Reversing list2.** Ask whether the new nodes should come out in the order they went in. Let them run `list2-order`.

## Prerequisites

- Linked lists: following next links, and changing them.
- Keeping a pointer to a node before changing the link after it.
