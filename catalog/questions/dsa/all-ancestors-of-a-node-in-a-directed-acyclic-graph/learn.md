## Pattern

Work along the graph in an order where each node comes after its parents, and let every node collect what it inherits from them.

## Key insight

An ancestor is either a parent or an ancestor of a parent. Once the nodes are in an order where parents come first, each node's full set is just its parents' sets plus the parents themselves. Copy that forward to the children, one node at a time.

## Questions that lead there

1. The brute force checks every pair of nodes. How many pairs is that for 1,000 nodes?
2. Take a node with no incoming links. What ancestors does it have?
3. Take a node with one parent. How is its ancestor set related to the parent's?
4. What order of the nodes guarantees that a node's parents come before it?
5. Once a node is processed, which sets does it change, and when can you be sure those sets are complete?

## Traps

- **Only direct parents.** Ask: "Can a node have an ancestor it can't reach in one step?" Let them run `chain-five`.
- **The same ancestor from two routes.** Ask: "How many routes lead from the first node to the last? Does each one add a new name?" Let them run `diamond-join`.

## Prerequisites

- Adjacency lists and a queue or stack for searching a graph.
- Knowing what a directed acyclic graph is and why its nodes have an order where every link goes forward.
