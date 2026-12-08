## Pattern

Two markers moving through a linked list at a fixed distance from each other.

## Key insight

If one marker starts a fixed number of steps ahead of the other, then when the front one reaches the end, the back one is at the node that is the right distance from the end. A placeholder node in front of the head makes the first node no different from the others.

## Questions that lead there

1. How would you find the node if you knew the length of the list? What does that cost?
2. Can you learn the length and find the node in one walk instead of two?
3. If one marker is 3 steps ahead of another, where is the back one when the front one reaches the end?
4. What is the right number of steps ahead, given that n counts the last node as 1?
5. What goes wrong if the node to remove is the first one? How could a placeholder help?
6. What do you unlink, and from which marker?

## Traps

- **Forgetting that the head can go.** Without a placeholder, the list's first node needs its own case. Let them run `remove-head-of-four`.
- **Moving the lead only n steps.** Then the gap is one short and the wrong node is removed. Let them run `remove-middle`.
- **Counting the last node as zero places from the end.** Then the removal is one node off at the tail. Let them run `pair-remove-tail`.

## Prerequisites

- Linked lists: following `next` and changing a link.
- Two indices or pointers that move together.
