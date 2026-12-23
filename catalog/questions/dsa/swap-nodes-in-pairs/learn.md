## Pattern

Relink a linked list in place, one pair at a time, with a placeholder node in front of the head.

## Key insight

A pair touches three links: one in each of its two nodes, and one in the node before it. So keep `front` on the node just before the next pair. After a swap, that node is the old first node of the pair, because it is now last.

## Questions that lead there

1. Show `question`. Which nodes move, and which one stays?
2. If the nodes were in an array, how would you do it? What does the array cost?
3. Now swap only the first two nodes, 7 and 4, by links. Which links change?
4. Which of those links belongs to a node outside the pair? The first pair has no node before it, so what could you add?
5. Show `pairs`, then step through it. Where does `front` go after each swap, and why there?
6. Show `links` and step to where `first` and `second` are named. Only `second` leads to the rest of the list. So which link do you write first?
7. Step on. Why does 4 drop out of the list below, and why isn't it lost?
8. Which link brings it back?
9. What if `front` moved to `second` instead? Ask for a guess, then step through `wrong-front`.
10. When does the loop stop, and what happens to 5?

## Traps

- **Moving front to the wrong node.** Ask: "After the swap, which node of the pair is last?" Let them run `long-run-trap`.
- **Turning second back too early.** If the second node turns back before the first node leads past the pair, the rest of the list is lost. Let them run `example-1`.
- **Dropping the leftover node.** Ask: "Where does a node with no partner go?" Let them run `odd-leftover-trap`.
- **Returning the old head.** It is now the second node of the list. Let them run `one-pair`.
- **Too few nodes for a pair.** Ask what comes back for one node, and for none. Let them run `single-node`, then `empty-list`.

## Prerequisites

- Walking a linked list node by node.
- Changing `next` links without losing the rest of the list.
