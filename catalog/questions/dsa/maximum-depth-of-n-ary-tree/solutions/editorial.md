## Walk, carrying the depth

The longest path can run under any child, and the root doesn't tell you which one. So a walk that picks one child and skips the rest can miss it.

The simplest such walk always goes to the first child and counts nodes on the way. The picture below runs it on the fourth example. Blue nodes are counted, and crossed-out nodes are never looked at.

<figure data-figure="first-child"></figure>

It returns 2, but the answer is 4. Counting every node fails too: that gives 8, but no single path holds all 8 nodes.

So we have to visit every node. We could follow each leaf's path from the root and count it. But paths share their top nodes, so we would count those again and again. On a long chain with many leaves near the bottom, that is O(n × d) work, where d is the depth of the tree.

There is no need to recount. A path to a child is the path to its parent plus one node, so a child is always one deeper than its parent. The picture below puts the nodes in rows by depth, then tints the longest path.

<figure data-figure="depth-from-parent"></figure>

The deepest node must be a leaf, because a child would be deeper still. So the longest path ends at the deepest node, and the answer is the largest depth of any node.

Now we need a walk that knows each node's depth when it arrives. We keep a stack, a pile where the last node added leaves first. Each node goes on the stack together with its depth, starting with the root at depth 1. Each pass pops one node, updates `best`, and pushes the node's children with a depth one higher.

This is a depth-first search, or DFS, with its own stack. The picture below runs it on the same tree. Watch the step after 71 is popped. The walk jumps from depth 3 to node 35, on another branch. It still knows that 35 is at depth 2, because that was stored when 35 was pushed.

<figure data-figure="carry-depth"></figure>

### Why it is correct

The root's depth is right, and each child gets its parent's depth plus one, so every depth is right. Every node is pushed once, by its only parent, so none is missed. When the stack is empty, `best` has been compared with every depth in the tree.

Two slips are common. Starting the root at depth 0 counts the steps between nodes, not the nodes, so a single node gives 0 instead of 1. And an empty tree has no root to push, so we return 0 before the loop.

### Cost

Each node is pushed once and popped once, so the time is O(n) for n nodes. The stack can hold almost all of them: a root with 9,999 children puts them all on it at once. So the space is O(n).

### The same idea with recursion

A leaf has depth 1. Any other node has one plus the largest depth among its children. That gives a short recursive function, also O(n) time. It keeps one call open for each node on the current path, which can be 1,000 here. Python's default limit is about 1,000 nested calls, so the stack above is the safer choice.
