## Pattern

Go once round a circle with a counter, and use the count to decide which half each node belongs to.

## Key insight

Only two links go from one half to the other. Turn each one back to the head of its own half, and one circle becomes two. Every other link stays as it was.

## Questions that lead there

1. Show `question`. If you keep following the arrows, how do you know when to stop?
2. There are six nodes. How many does each new list get, and which node is the last one of the first list?
3. Show `two-links` up to the two colours. Which links go from one colour to the other?
4. Where should each of those two links lead instead? Now show the links turned back.
5. If the circle had 10,000 nodes, how many links would have to change?
6. Show `halve`, then step through it. What does the code compare at each node?
7. Look at the step where i reaches half. Why does that node go to the second list and not the first?
8. The code returns two plain lists. Where are the two links that turned back?
9. You get only the head node, and no count. How could you find the last node of the first half?

## Traps

- **One node too many in the first list.** Ask which list the node at position half belongs to. Let them run `example-1`: the second list comes back empty.
- **Filtering out zeros.** Ask whether a node that holds 0 is still a node. Let them run `zeros`: both lists come back empty.
- **With real nodes, losing the second half.** Ask what still leads to the second head once the first link has turned back. No test here catches it, so talk it through on the picture.
- **With real nodes, forgetting the second link.** Ask where the very last node leads now. It must not go back to the old head.

## Prerequisites

- Lists, and one pass over them with a position.
- What a linked list is: nodes, each with a link to the next.
