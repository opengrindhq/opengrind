A graph has nodes, and each node has a value and a list of neighbours. Links go both ways: if one node lists another as a neighbour, the other lists it back. The graph is connected, so every node can be reached from every other.

You are given one node of the graph. Return a deep copy of the whole graph: a new node for every node, with the same value, linked to the new nodes in the same order as the original's links. No node of the copy may be an original node.

<figure data-figure="question"></figure>

The input is written as a list with one entry per node. Each entry holds the node's value, then the positions of its neighbours in the list. The first entry is the node you are given.

Your copy is written the same way: the nodes are numbered depth first from the node you return, following each node's neighbours in order. It must match the original written that way. If the graph is empty, you are given no node, and you return none.

## Constraints

- The graph has at most 100 nodes, and it may be empty.
- Each value is between 1 and 100, and no two nodes share a value.
- No link is repeated, and no node is linked to itself.
- The graph is connected.
