## Pattern

Best-first search where the cost of a path is a product of positive weights, so the cheapest product to a node is settled first.

## Key insight

Every weight is at least 1, so extending a path never lowers its product. Once the smallest product to a node has been taken from the queue, no later path can beat it. A node is finished at that moment, and its edges can be offered their products.

## Questions that lead there

1. What is the product of a path with one edge? With two edges?
2. Does the path with the fewest edges have the smallest product? Try a direct heavy edge against a longer light chain.
3. If two paths reach the same node, which one can ever matter after that node?
4. Can extending a path ever make its product smaller here?
5. So which node should you finish next, and why is finishing it early safe?
6. What structure gives you the smallest unfinished node quickly?

## Traps

- **Taking the fewest edges.** Ask: is one heavy edge always worse than a longer chain of light ones? Let them run `hop-trap`.
- **Ordering by the sum of weights.** Ask whether a bigger total can still have a smaller product. Let them run `sum-trap`.
- **Following the lightest edge.** Ask what the cheapest first step leads onto. Let them run `lightest-trap`.
- **Treating edges as two-way.** Ask which way the edge points. Let them run `dead-end`.

## Prerequisites

- Directed graphs and adjacency lists.
- The idea of a shortest path search, where the first time a node is finished its distance is final.
- Priority queues, and how to skip stale entries.
