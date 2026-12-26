## Pattern

Dijkstra's algorithm with multiplied weights: take the smallest product still waiting, then try its node's edges.

## Key insight

Every weight is at least 1, so a path's product never drops as the path grows. Take the smallest product among all the waiting entries. No other path can grow into a smaller one at that node, so its product is final. Try its edges once, and repeat until the destination is taken.

## Questions that lead there

1. Show `question`. What is the product of each path from src to dest?
2. If you extend a path by one more edge, what can happen to its product?
3. Could you stop at the first path that arrives? Show `fewest`, then step through it. What came too late?
4. Could you follow the lightest edge from each node? Show `lightest`, then step through it. What did the walk fail to compare?
5. Is the smallest total always the smallest product? Show `totals`, then step through it. Which entry should have been taken first at node 3?
6. Show `finish` and take the first step. Products 2 and 3 are waiting. Which one can't be beaten any more, and why?
7. Step on. The destination has 10 now. Why don't we stop there?
8. The 6 arrives, and the old 10 is still waiting. What should happen to the 10 if it ever comes out?
9. Finish `finish`. Why is it safe to stop when the destination is taken?
10. What do you return if nothing is left waiting and the destination was never taken?

## Traps

- **Taking the fewest edges.** Ask: "Can three light edges beat one heavy edge?" Let them run `hop-trap`.
- **Ordering by the total of the weights.** Ask whether a larger total can have a smaller product. Let them run `sum-trap`.
- **Following the lightest edge.** Ask what the lightest first edge leads onto. Let them run `lightest-trap`.
- **Stopping when the destination first gets a product.** Ask whether a smaller one could still be waiting. Let them run `example-1`.
- **Treating edges as two-way.** Ask which way each edge points. Let them run `dead-end`.
- **Keeping products in 32-bit integers.** Ask how large sixteen weights of 9 make the product. Let them run `nine-chain`.

## Prerequisites

- Directed graphs, and a list of outgoing edges for each node.
- Min-heaps: how to take the smallest entry first, and what that costs.
