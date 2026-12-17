## Pattern

Two pointers moving through a linked list a fixed gap apart, with a dummy node in front of the head.

## Key insight

The node before the one to remove is always n + 1 links from the end. So keep two markers that far apart: when the front one reaches the end, the back one is on that node.

## Questions that lead there

1. Show `question`. The links only go forward. Once you reach the last node, how could you get back to the one to remove?
2. To take a node out, which node's link has to change? Which node of the list has no node before it, and what could we put there?
3. What if you stored every node on the way? How far back in the store is the node whose link changes? Show `store`, then step through it.
4. What does the store cost, and how many of its nodes did you use?
5. If you knew the length, how many steps from the dummy node would you take? Show `count`, then step through it.
6. How many links is the node before the target from the end? Does that depend on the length?
7. Put one marker that many links ahead of another and move both. Where is the back one when the front one reaches the end? Show `walk`, then step through it.
8. What if the first node is the one to remove? Where does `lag` end up? Show `first-node`, then step through it.
9. What do you return, and why not `head`?

## Traps

- **Forgetting that the head can go.** Ask which node is before the first one. Show the first-node picture, then let them run `remove-head-of-four`.
- **A gap of n instead of n + 1.** Then lag stops on the node to remove, not before it, and the node after it goes. Let them run `remove-middle`.
- **Returning the old head.** Ask what head names after the first node is unlinked. Let them run `pair-remove-head`.
- **Counting the last node as zero from the end.** Ask which node n = 1 removes. Let them run `pair-remove-tail`.

## Prerequisites

- Linked lists: following `next`, and changing a link to take a node out.
- Variables that hold a node, and moving them along the list.
