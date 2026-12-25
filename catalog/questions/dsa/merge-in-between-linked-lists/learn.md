## Pattern

Splicing a linked list: find the nodes at each join, then change the links between them.

## Key insight

Only two links change. The node before the gap leads to the head of list2, and the end of list2 leads to the first node after the gap. Find all three nodes before writing either link, because changing the link of the node before the gap cuts off the rest of list1.

## Questions that lead there

1. Show `question`. Which nodes come out, and what should the final list be?
2. In that final list, which links are new? Which were already there?
3. So which nodes do we have to find?
4. The head is position 0. How many steps from the head reach the node just before position a?
5. From that node, how many steps reach the first node after the gap? Try it with a = 2 and b = 3.
6. How do you find the end of list2 when nobody tells you its length?
7. Show `splice`, then step through it. Stop when 3 is linked to 20. What happened to 7 and 4 in the lower row, and how can we still reach them?
8. Which link brings them back?
9. What if we had counted the head as position 1? Show `one-late`, then step through it. Which node stayed, and which was lost?
10. Can the head of the result ever be a different node? Why not?

## Traps

- **Forgetting the second link.** Ask what the end of list2 leads to. Let them run `tail-kept`.
- **Counting positions from one.** Ask which node is at position 2 when the head is position 0. Let them run `removal-in-middle`.
- **Writing the first link too early.** Ask where a walk from the node before the gap goes once its link has changed. Let them run `long-gap`.
- **Reversing list2.** Ask what order the new nodes should come out in. Let them run `list2-order`.

## Prerequisites

- Linked lists: following next links, and changing them.
- Keeping a name on a node before changing the link that leads to it.
