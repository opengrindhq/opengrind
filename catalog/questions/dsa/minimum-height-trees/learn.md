## Pattern

Shrink a tree from the outside in, one layer of leaves at a time, until only its centre is left.

## Key insight

The best root is the middle of the longest path. Every round removes the outermost nodes, so the last nodes left are the ones farthest from every leaf. A path with an odd number of links has two middle nodes, so there can be two answers.

## Questions that lead there

1. Take the path of five nodes in a line. Where is its centre, and what is the height rooted there?
2. What is the longest path in a tree, and where would a root have to be on it?
3. If you remove all the leaves at once, what does every branch lose?
4. How many nodes are left when the tree has one or two nodes? Why does the process stop there?
5. What happens to a node with two links after its leaf neighbour is removed?

## Traps

- **Picking the busiest node.** Let them run `hub-trap`. Ask whether the number of links tells you how deep the tree goes.
- **Returning one centre.** Let them run `even-path`. Ask what happens to the second middle node.

## Prerequisites

- Graphs as adjacency lists.
- Breadth-first search and distances.
- Counting degrees, and what a leaf is.
