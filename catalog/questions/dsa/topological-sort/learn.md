## Pattern

Repeatedly place a node that nothing unplaced is waiting on, then let the nodes it was holding back move up.

## Key insight

A node with no unplaced node pointing into it is always safe to place next. Placing it can only free up more nodes, never block one. So the order can be built greedily, one free node at a time.

## Questions that lead there

1. Which node could go first in any valid order? What is true about it?
2. After you place it, which nodes might now be free?
3. How would you know a node is free without scanning every node each time?
4. What does a count of arrows pointing into each node tell you?
5. When the count of a node drops, what should happen to it?

## Traps

- **Node number order.** Ask: "Do arrows always go from a smaller number to a bigger one?" Let them run `index-order-trap`.
- **Most arrows first.** Ask whether a busy node must come before the node that points into it. Let them run `busy-node-trap`.

## Prerequisites

- Arrays and simple loops.
- Lists used as queues.
- What a directed graph is, and what it means for a node to point to another.
