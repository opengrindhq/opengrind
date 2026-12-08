## Why the cheapest first step is safe

Every weight is at least 1, so adding an edge to a path never lowers its product. That is the same property that makes a shortest path search work, with multiplication where that search would add.

Trying every path is correct but hopeless: the number of paths can grow exponentially with the number of edges.

## Smallest product first

Keep the best product found so far for each node, and a priority queue of (product, node) pairs ordered by product. Start with the source at product 1. Repeatedly pop the smallest pair. If that node is already finished, skip it. Otherwise mark it finished, and for each outgoing edge, multiply the product by the edge weight and offer it to the node at the other end if it beats that node's best.

When the destination comes off the queue, its product is final, so return it. If the queue empties first, return -1.

## Why it works

When a node is popped for the first time, no unfinished path can beat its product. Any such path must leave the finished area through a node still in the queue, and that node already has a product at least as large. Weights never shrink a product, so the path can only get bigger.

## Walkthrough

On the first example, with edges 0 to 1 (2), 1 to 3 (5), 0 to 2 (3) and 2 to 3 (2):

| Step | Pop (product, node) | Offers | Best so far |
|---|---|---|---|
| 1 | (1, 0) | node 1 gets 2, node 2 gets 3 | 1: 2, 2: 3 |
| 2 | (2, 1) | node 3 gets 2 times 5 = 10 | 3: 10 |
| 3 | (3, 2) | node 3 gets 3 times 2 = 6, better | 3: 6 |
| 4 | (6, 3) | destination reached | answer 6 |

## Complexity

Each edge is offered once, when its start node is finished, and each push or pop costs O(log m). Time is O((n + m) log m) and space is O(n + m) for the graph and the queue.
