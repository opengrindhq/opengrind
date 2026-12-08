## Walk every path

A path from the source ends at exactly one node, and each visit in a depth-first walk from the source is one such path. So counting the visits counts the ways. Walk every edge out of every visited node, adding one for each visit, then take the total modulo 1000000007. The number of paths can be enormous, so this is exponential: O(number of paths) time and O(V) space for the recursion.

## Pass counts along edges

The ways to reach a node are the sum of the ways to reach each node with an edge into it, plus nothing else, since the source starts with one way. Put the nodes in an order where every node comes after all the nodes pointing into it. Give the source one way, push each node's count along its outgoing edges, and add up every node's count at the end. Nodes the source cannot reach keep zero.

Getting that order takes one pass over the in-degrees (Kahn's method). After that each edge is used once: O(V + E) time and O(V + E) space.

Walk through the first example: `n = 4`, edges 1 to 2, 1 to 3, 2 to 4, 3 to 4, source 1. The order is 1, 2, 3, 4.

| Node | Ways come from | Ways |
|---|---|---|
| 1 | the source | 1 |
| 2 | node 1 | 1 |
| 3 | node 1 | 1 |
| 4 | nodes 2 and 3 | 1 + 1 = 2 |

Total: 1 + 1 + 1 + 2 = 5.
