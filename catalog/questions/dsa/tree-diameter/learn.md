## Pattern

Two breadth-first searches in a row. The first finds one far end of the tree, and the second measures from that end.

## Key insight

The node farthest from any given node is an end of some longest path. So one search finds a good end, and a second search from it finds the longest path.

## Questions that lead there

1. Measure how far each node is from node 0. Does the longest path have to start at node 0?
2. If node 0 sits in the middle of the longest path, where can its two ends be?
3. Suppose you pick the node farthest from node 0 and call it `a`. Why must `a` be an end of some longest path?
4. Once you are at `a`, what does a search from `a` tell you?
5. How many steps does one search take, and how many do you need for every node?

## Traps

- **Measuring from node 0 only.** Ask: "Where does the longest path start in your tree?" Let them run `one-sweep-trap`.
- **Adding the two deepest branches at node 0.** Ask whether the longest path must pass through node 0. Let them run `root-branch-trap`.
- **Counting nodes instead of edges.** Ask how many edges a single node has. Let them run `one-node`.

## Prerequisites

- Breadth-first search, and what the distances it finds mean.
- A tree has exactly one path between any two nodes.
