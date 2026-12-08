## Write each value with its child count

Walk the tree from the root. For each node, write its value and then how many children it has, and move on to the children in their given order. The string is those pairs joined by commas.

Rebuilding reads the pairs in the same order. Keep a stack of nodes that still expect children, each with a count of how many are left. A new node is added to the node on top of the stack. When that node has no children left to read, it leaves the stack. A node with a child count above zero goes on the stack for the nodes that follow it.

Each node is written once and read once, so both calls take `O(n)` time and `O(n)` space. The walk uses an explicit stack rather than recursion, so a line of 1000 nodes is no problem.

Walk through example 1. The tree has 1 with children 3, 2 and 4, and 3 has children 5 and 6. Serializing gives `1:3,3:2,5:0,6:0,2:0,4:0`. Reading it, 1 is the root with three children to read. The token `3:2` attaches to 1 and opens 3 with two to read. `5:0` and `6:0` go under 3, which closes it. `2:0` and `4:0` finish the children of 1, and the tree is back.
