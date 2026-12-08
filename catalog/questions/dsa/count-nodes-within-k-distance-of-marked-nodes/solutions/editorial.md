## Measure from every marked node

Run a breadth-first search from each marked node. Keep, for every node, the largest distance seen so far. A node counts when that largest distance is below K. This is correct, but with many marked nodes it is slow: `O(m * n)` time and `O(n)` space, where `m` is the number of marked nodes.

## Measure from two marked nodes

In a tree, the farthest marked node from any node is always one of two marked nodes: the pair that are farthest apart. So only a few searches are needed.

Pick any marked node and search from it. Take the marked node a with the largest distance. Search from a, and take the marked node b with the largest distance from a. Search from b too. For each node, the larger of its distance from a and its distance from b is its largest distance to any marked node. Count the nodes where that value is below K.

Walkthrough on the first example: the edges are 0-1, 1-2, 2-3, 1-4, 4-5, the marked nodes are 0 and 5, and K is 4. Starting at 0, the marked nodes are at distances 0 and 3, so a is 5. From 5, the marked nodes are at distances 0 and 3, so b is 0. Node 3 is 4 from node 5 and 3 from node 0. The larger is 4, which is not below 4, so it is not counted. Node 2 is 3 from node 5 and 2 from node 0. The larger is 3, so it counts. Counting the same way gives nodes 0, 1, 2, 4 and 5, so the answer is 5.

The method uses three breadth-first searches, each `O(n)`. Total: `O(n)` time and `O(n)` space for the adjacency lists and distances.
