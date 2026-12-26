## Pattern

Search outward from one start node and never enter a node that isn't allowed. Count the nodes the search takes.

## Key insight

If a node is reached, each of its clear neighbours is reached too. A search that never enters a blocked node also never sees what lies past it, so one pass counts exactly the reachable nodes.

## Questions that lead there

1. Show `question`. Which nodes can you walk to from node 0?
2. Nodes 6 and 7 aren't blocked. Why can't you reach them?
3. In a tree, how many paths join node 0 and a given node? So how could you test one node?
4. Show `climb`, then step through it. Which nodes get checked more than once?
5. How many checks could that be on a chain of 100,000 nodes?
6. Suppose you stand on a node you have already reached. What do you know about its clear neighbours, without climbing?
7. What should the search do when it meets a blocked node? What happens to the nodes past it?
8. Show `search`, then step through it. When do nodes 6 and 7 drop out, and did we ever look at them?
9. Each edge can be walked both ways. What stops a child from putting its parent back?
10. How many times is each node taken, and each edge looked at?

## Traps

- **Counting a blocked node.** Ask: "Can you reach a node that you are not allowed to step on?" Let them run `blocked-leaf`.
- **Storing each edge one way.** Ask: "Can you walk an edge from either end?" Let them run `reversed-edges`.
- **Walking through a blocked node.** Ask: "Once a walk is stopped at a blocked node, can it still get to the other side?" Let them run `chain-through`.
- **Counting every node that isn't blocked.** Ask: "Is a free node always one you can walk to?" Let them run `example-2`.

## Prerequisites

- Storing a graph as a list of neighbours for each node.
- A stack or a queue of nodes still to visit, and a mark for nodes already seen.
