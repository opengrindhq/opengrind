## Pattern

Topological sort with counts and a queue, known as Kahn's algorithm: place a free node, then free the nodes that waited on it.

## Key insight

A node is safe to place once no unplaced node points to it. Placing it changes only the nodes its own arrows point to, so a count for each node replaces scanning every arrow again.

## Questions that lead there

1. Show `question`. Node 4 points to node 0. What does that say about the answer?
2. Which nodes could go first? What is true of both of them?
3. After you place one, how could you find the next with no cleverness at all? Show `scans`, then step through it.
4. Look at node 5 in the free column. What is each new scan finding out again?
5. When one node is placed, which other nodes can be affected?
6. Can a free node ever stop being free?
7. What one number per node would tell you when it becomes free? Show `counts-queue` at its start.
8. Node 5 is placed, and node 2 drops from 2 to 1. Should node 2 join the row? Step through and check.
9. Why can the answer and the queue share one list?
10. How many times is each arrow read?

## Traps

- **Node number order.** Ask: "Does every arrow go from a smaller number to a bigger one?" Let them run `index-order-trap`.
- **Most arrows first.** Ask whether a node with many arrows can still be waiting on another. Let them run `busy-node-trap`.
- **Joining on any drop.** Ask what still points to node 2 when its count is 1. Let them run `example-4`.
- **Starting with one free node.** Ask how a node that nothing points to would ever join later. Let them run `no-arrows-five`.

## Prerequisites

- Arrays and simple loops.
- A queue: a list served from the front.
- What a directed graph is, and what it means for a node to point to another.
