## Pattern

Work through a directed graph in an order where every node comes after its parents, so each node can build on what its parents already know. This is a topological order.

## Key insight

An ancestor is either a parent or an ancestor of a parent. Once every parent has had its turn, a node's set is complete. It can pass that set, and itself, to each of its children.

## Questions that lead there

1. Show `question`. No link joins node 4 to node 1. Is 4 still an ancestor of 1?
2. How would you find every ancestor with no cleverness at all? Once they say to search every pair, show `pair-searches`, then step through it.
3. How many searches is that for 1,000 nodes? What does one search tell the next?
4. Look at the last link of any path into a node. Which nodes can it start from?
5. So if you had the complete set of each parent, how would you build the node's own set?
6. When is a parent's set complete? What does that say about the order to take the nodes in?
7. Which nodes can go first in such an order? Show `parents-first`, then step through it.
8. Now take the nodes in that order. What should each one give its children? Show `pass-on`, then step through it.
9. What if the same ancestor arrives through two parents? Show `two-paths`, then step through it.

## Traps

- **Listing only the parents.** Ask: "Can a node have an ancestor it has no direct link from?" Let them run `chain-five`.
- **Listing the same ancestor twice.** Ask: "How many paths lead from node 0 to node 3? Does each one add a new ancestor?" Let them run `diamond-join`.
- **Taking the nodes in number order.** Ask: "Node 2 passes on its set before 4 has had its turn. What does node 1 miss?" Let them run `example-3`.
- **Forgetting to sort.** Ask: "In what order did node 1 learn about 3, 4 and 2?" Let them run `example-3`.

## Prerequisites

- Graphs as nodes and links, with a list of children for each node.
- Searching forward from a node with a stack or a queue.
- Sets, and why adding the same item twice changes nothing.
