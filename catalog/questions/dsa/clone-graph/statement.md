A graph has nodes, and each node has a value and a list of neighbours. Links go both ways: if one node lists another as a neighbour, the other lists it back. The graph is connected, so every node can be reached from every other.

You are given one node of such a graph. Return a deep copy of the whole graph. Every node in the copy is new and holds the same value as its original, and the links match the original's links, in the same order. No node of the copy may be an original node.

The input is written as a list with one entry per node. Each entry holds the node's value, then the positions in the list of its neighbours. The first entry is the node you are given.

Your copy is judged by its shape: write the returned graph the same way, numbering the nodes depth first from the node you return, following each node's neighbours in order. It must match the original written that way, and none of its nodes may be an original one. If the graph is empty, return an empty graph.

## Constraints

- The graph has at most 100 nodes, and it may be empty.
- Each value is between 1 and 100, and no two nodes share a value.
- There are no repeated links and no node is linked to itself.
- The graph is connected.
