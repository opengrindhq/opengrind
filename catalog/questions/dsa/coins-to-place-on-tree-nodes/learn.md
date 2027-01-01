## Pattern

Carry a small summary up a tree: each node builds its own from its children's, finishing each child before its parent.

## Key insight

The best product of three uses the three largest costs, or the largest with the two smallest. So each subtree only has to hand up those five nodes, however big it is.

## Questions that lead there

1. Show `question`. Which nodes are in the subtree of node 0? Why does node 3 get 0 coins, and node 4 just 1?
2. Take the costs 5, 1, -10 and -9. Which three multiply to the most?
3. How many of the three costs can be negative if the product is positive?
4. So with the costs in order, which two products are worth comparing? What if both are negative?
5. How would you find the coins of every node straight from that? Show `sort-each`, then step through it.
6. Step back to the root and then node 1. How much of the sorting was done twice? How bad does that get on a long chain?
7. Suppose a child has 1,000 nodes below it. Which of them could its parent's two products ever use?
8. Why can a cost in the middle never come back higher up the tree?
9. So what does each node gather, and what does it hand up? Show `keep-five`, then step through it. Before each step, ask which nodes get crossed out.
10. Which nodes have to be finished before a node's turn? How do we get that order from the walk?
11. What else must a node know before it can use the two products? Show `read-coins`, then step through it.

## Traps

- **Multiplying only the three largest costs.** Ask what two negative costs multiply to. Let them run `negative-pair-trap`.
- **Handing up only the three largest.** The pair of negatives is lost on the way up. Let them run `example-2`.
- **Gathering the same node twice.** In a small subtree a node is among the smallest and the largest. Let them run `mixed-tree`.
- **Returning a negative product.** Let them run `all-negative-star`.
- **Giving a small subtree 0 coins.** Fewer than three nodes means 1 coin. Let them run `two-nodes`.
- **Multiplying in 32 bits.** Ask how big three costs of 10,000 get. Let them run `limit-path`.

## Prerequisites

- Storing a tree as a list of neighbours for each node.
- Walking a tree from its root, with a stack or with recursion.
- How minus signs cancel in a product.
