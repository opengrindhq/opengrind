## Copy each node with a stack of pairs

A deep copy needs a new node at every position in the tree, and each new node has to sit under the copy of its parent. So the walk keeps pairs: an original node and the copy made for it.

Start with the root and a new node holding its value, and put that pair on the stack. Then repeat: pop a pair. For each child of the original, make a new node with the child's value, add it to the copy's children in order, and push the pair of that child and its new node. When the stack is empty, every node has been copied.

Take the chain `[3, 8, 1, 6]` from the second example. The first pop is the pair for 3, which gives 8 a new copy under the copy of 3. The next pop is the pair for 8, which gives 1 a copy under 8. Then 1 gets a copy of 6. The last pop finds 6 has no children, and the stack is empty. Four pops, one per node, and the copy is a new chain of four nodes.

Children are added in the order the original lists them, so the copy keeps that order. A tree has no node with two parents, so no node is copied twice.

Complexity: O(n) time, where n is the number of nodes, since each node is popped once and makes one new node. O(n) space for the copy, and the stack holds at most n pairs.
