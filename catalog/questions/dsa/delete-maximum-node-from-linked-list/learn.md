## Pattern

One walk along a linked list that remembers the best node so far and the node just before it.

## Key insight

To take a node out of a singly linked list, you change the link in the node before it. The walk stands on that node one step before it meets the largest one. So save both nodes each time a new largest is found, and no second walk is needed.

## Questions that lead there

1. Show `question`. Two nodes hold the largest value. Which one goes, and which one stays?
2. To take a node out, which node's link has to change?
3. How early can you be sure which node is the largest?
4. How would you do it with no cleverness at all? Show `two-walks`, then step through it.
5. In the second walk, why does `prev` look at the node after it and not at its own value?
6. What did the second walk find that the first one didn't keep?
7. When `cur` finds a new largest node, where is `prev` standing? Show `one-walk`, then step through it.
8. When `cur` is smaller than `best`, why must `best_prev` stay while `prev` moves on?
9. Look at the last node, which only equals the best. Why does `best` stay?
10. What if the largest value is in the head? What is in `best_prev` at the end, and what do you return?

## Traps

- **Replacing the best node on a tie.** Ask: "If two nodes share the largest value, which one should go?" Let them run `tie-trap`.
- **Forgetting that the head can be the largest.** No node is before it, so there is no link to change. Let them run `head-max`, then `single-node`.
- **Moving the saved node before at every step.** Ask where it is when the walk ends, and whether it still sits just before the largest node. Let them run `example-3`.
- **Starting the largest value at zero.** Ask what happens when every value is below zero. Let them run `all-negative`.
- **Deleting every node with the largest value.** Only one goes. Let them run `all-equal`.

## Prerequisites

- Linked lists: following a link to the next node, and changing a link to take a node out.
- Variables that hold a node, and moving them along the list.
- Finding the largest number in a list with one loop.
