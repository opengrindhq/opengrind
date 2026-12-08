Picture a family tree of nodes, where each node has at most two children. Every node holds one whole number, and no two nodes hold the same number. The tree's top node is called the root. You are also given a number `start`.

At minute 0, the node holding `start` becomes infected.

From then on, every minute, each healthy node that is next to an infected node becomes infected too. Two nodes are next to each other when one is the parent of the other.

Return the number of minutes until every node in the tree is infected.

## Constraints

- The tree has between 1 and 100,000 nodes.
- Each node holds a whole number from 1 to 100,000.
- The number `start` is held by some node in the tree.
