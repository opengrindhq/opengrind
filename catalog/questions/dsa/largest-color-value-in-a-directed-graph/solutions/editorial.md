## Walk every path

From each node, walk every path that follows the arrows. Keep a count of each color on the current walk, and record the largest count seen. If a walk comes back to a node already on it, the graph has a loop, and the answer is -1. Every path gets checked, so the answer is right. But a graph can have far too many paths to list. A chain of 100,000 nodes alone has about 5 billion walks starting from its nodes. Time grows with the number of paths; space is O(n).

## Sort the nodes, then pass tallies along the arrows

Give each node a tally of 26 numbers: the most nodes of each color on any path that ends at it.

Put the nodes in an order where every arrow points forward. Start with the nodes that have no arrows coming in. When a node is taken, all the nodes pointing into it were taken earlier, so its tally is final once its own color is added. Pass the tally along each outgoing arrow, keeping the larger count for each color.

Work through `xyxxz`, with arrows 0 to 1, 1 to 2, 1 to 3 and 3 to 4. Node 0 goes first: x = 1. Node 1 takes that tally and adds y: x = 1, y = 1. Nodes 2 and 3 each take that tally. Node 2 adds x, making x = 2. Node 3 adds x, also making x = 2. Node 4 takes node 3's tally and adds z. The largest count seen is 2.

If some nodes are never taken, they sit on a loop, and the answer is -1.

Time is O(26 × (n + m)), since each arrow merges two tallies of 26 numbers. Space is O(26 × n).
