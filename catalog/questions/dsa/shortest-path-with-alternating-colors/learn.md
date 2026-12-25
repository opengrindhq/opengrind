## Pattern

Breadth-first search over states, where a state is a node together with the color the next edge must have.

## Key insight

Two walks at the same node can swap endings only if they need the same color next. So each node needs two numbers, one for each next color. The first arrival at each pair of node and color uses the fewest edges.

## Questions that lead there

1. Show `question`. What makes a walk valid here?
2. If the colors didn't matter, how would you find the fewest edges to every node?
3. Keep that search, but let each arrival remember the color it needs next. Show `once-per-node`, then step through it. Which walk gets thrown away?
4. Node 3 ends with -1. Can you find a valid walk to it by hand?
5. Two walks stand on node 2. What can one of them do that the other can't?
6. So what must we remember besides the node? How many of these pairs does a graph of `n` nodes have?
7. Which pairs does the search start from? Show `two-per-node`, then step through it.
8. Node 2 gets two numbers. The larger one is not its answer, so why keep it?
9. In the last step, an edge leads to a pair that already has a number. Why is it safe to skip?
10. How do you get each node's answer from its two numbers?

## Traps

- **Ignoring the colors.** Ask: "Can your walk take two red edges in a row?" Let them run `red-chain-trap`.
- **Marking each node once.** Ask: "Which color does the walk need next after its first arrival?" Let them run `revisit-trap`.
- **Starting only with red next.** Ask what happens when the only edge out of node 0 is blue. Let them run `blue-first`.
- **Returning 0 for a node no walk reaches.** Ask what the answer should be there. Let them run `disconnected`.

## Prerequisites

- Breadth-first search and its queue, a line where the first in is the first out.
- Edge lists: for each node, the nodes its edges lead to.
