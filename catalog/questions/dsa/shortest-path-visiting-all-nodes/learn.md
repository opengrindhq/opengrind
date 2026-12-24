## Pattern

Breadth-first search where a state is more than a position: here, the node you are at and the set of nodes touched so far.

## Key insight

Two walks at the same node with the same nodes touched can be finished in exactly the same ways, so only the shorter one matters. Search over those pairs. Each edge costs 1, so the first pair taken with every node touched is a shortest walk.

## Questions that lead there

1. Show `question`. Where would you start, and which node must the walk pass through more than once?
2. Any walk meets the nodes for the first time in some order. What does one order cost? Show `every-order`, then step through it.
3. How many orders do twelve nodes have?
4. Two walks stand on the same node and have touched the same nodes. Does it matter how each got there?
5. So what is the least you must remember about a walk? What does crossing one edge change?
6. Each edge costs 1. Which search finds the fewest edges to reach something? Show `one-state`, then step through it.
7. In that picture, why was the move to the middle kept at step 2, but skipped at step 4?
8. Now three outer nodes. Show `back-again`, one stage at a time. Why is node 0 worth visiting again after three edges?
9. Why start from every node at once?
10. How many pairs can there be for twelve nodes?

## Traps

- **Never returning to a touched node.** Ask: "On a centre with four outer nodes, can a walk reach all of them without going back to the centre?" Let them run `star-four-trap`.
- **Starting at one fixed node.** Ask whether the best start depends on the graph. Let them run `centre-start-trap`.
- **Marking the node without the set.** Ask what happens to the second visit to the centre. Let them run `example-3`.

## Prerequisites

- Breadth-first search with a queue, and why the first arrival takes the fewest edges.
- Bitmasks: one number whose bits say which items are in a set.
