## Pattern

Two pointers moving through a linked list a fixed gap apart, with the node before the back one kept for the link change.

## Key insight

From the node k from the end, exactly k links lead off the end of the list. So keep two markers k links apart: when the front one runs off the end, the back one is on the node to move.

## Questions that lead there

1. Show `question`. The links only go forward. Once you reach the last node, how could you get back to the one to move?
2. If you knew the length, how many nodes would stand in front of the one to move? Show `count`, then step through it.
3. Why does the walk stop on the node before the one to move, and not on the node itself?
4. That was two walks. Stand on the node to move: how many links lead off the end? Does that depend on the length?
5. Put one marker that many links ahead of another and move both. Where is the back one when the front one runs off the end? Show `walk`, then step through it.
6. Which links have to change to bring the node to the front? Show `relink`, then step through it. Why does the link out of `prev` change first?
7. What if k is the length of the list? Where are `trail` and `prev` at the end? Show `first-node`, then step through it.
8. What do you return in each case?

## Traps

- **A gap of k - 1 instead of k.** Then trail stops one node too late, and the wrong node moves. Ask how many links lead from the last node off the end. Let them run `gap-trap`.
- **Forgetting that the node can already be first.** Ask which node is before the head. Show the first-node picture, then let them run `k-equals-length`.
- **Changing the moved node's link first.** Its old link was the only way to the rest of the list, so prev is pointed at the old head and the list loops. Let them run `example-1`.
- **Never changing the link out of prev.** Then prev still leads to the moved node, and the list loops. Let them run `last-node`.
- **Returning the old head.** The list then starts one node too late, and the moved node is lost. Let them run `two-nodes-k1`.

## Prerequisites

- Linked lists: following `next`, and changing a link to take a node out or put one in.
- Variables that hold a node, and moving them along the list.
