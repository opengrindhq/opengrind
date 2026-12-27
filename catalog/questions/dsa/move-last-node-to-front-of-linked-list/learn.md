## Pattern

Walk a singly linked list and stop one node early, so you hold the node whose link must change. Then change the links in a safe order.

## Key insight

Only two links change: the one into the last node, and the one out of it. The link into the last node belongs to the node before it, so that is where the walk must stop.

## Questions that lead there

1. Show `question`. What should the list read when you are done?
2. Compare the list before and after. Which links are different, and which stay the same?
3. The link into the last node has to go. Which node does that link belong to?
4. If you walk until you are on the last node, can you get back to the one before it?
5. So where should the walk stop? Standing on a node, how can you tell that the next node is the last?
6. Show `walk`, then step through it. Why can `prev` move on when there is a node two links ahead?
7. Now two links have to change. What would you lose if you cleared the link out of `prev` first, with nothing else saved?
8. Show `relink`, then step through it. Where does the new list end, and why?
9. What would happen if you skipped the cut? Read the list from the last node and keep going.
10. Which node do you return?
11. What if the list has only one node? What if it has none?

## Traps

- **Leaving the old link in place.** The new end still leads to the moved node, so the list is a circle. Ask what comes after the 4. Let them run `example-1`.
- **Cutting before saving the last node.** Once the link is cleared, nothing leads to that node. Ask how they would reach the last node now. Let them run `two-nodes`.
- **Walking onto the last node itself.** There is no way back to the node whose link must change. Ask which node they are standing on when the loop ends. Let them run `increasing`.
- **Forgetting the list of one node.** No node comes before the last, so looking two links ahead reads a link from nothing. Let them run `single-node`.
- **Forgetting the empty list.** There is no head to read a link from. Let them run `empty-list`.
- **Swapping the first and last values.** This looks right on two nodes, but the old first value lands at the end. Let them run `typical`.
- **Returning the old head.** The moved node is in front of it now, so it goes missing. Let them run `example-2`.

## Prerequisites

- Linked lists: following `next`, and changing a link.
- Variables that hold a node, and moving them along the list.
