## Write each value with its child count

A tree has a shape as well as values. The string must carry both, and a fresh codec must read the shape back with nothing else to go on.

The first idea is to write only the values, each parent before its children. The reader then has to guess where each value hangs. The picture below shows one guess on a small tree: hang each value under the one before it.

<figure data-figure="values-only"></figure>

A root with children 2 and 3 writes `1,2,3`. So does a line of 1, 2, 3. Two trees share one string, so no reader can always be right.

What is missing is where each node's children end. A closing mark after them could say so, but it must never look like a value. With `0` as the mark, a root 5 with one child 0 writes `5,0,0,0`. The reader takes the child for the mark and returns 5 alone.

A number does the job without a mark. Write each node as `value:count`, where the count is how many children it has. The reader then knows, as soon as it meets a node, how many children to wait for.

The picture below writes the first example. Watch the stack, where the last node put on is the first taken off. Children go on last one first, so the first child is on top and is written next.

<figure data-figure="write-counts"></figure>

The string is `1:3,3:2,5:0,6:0,2:0,4:0`. Each node comes before everything under it, and its children come in order. This walk is called preorder.

To read it back, keep a stack of open nodes: those still missing children, each with how many are left to read. A new node always hangs under the top one. A node leaves the stack when its last child arrives, and a new node with children of its own goes on top.

The picture below rebuilds the tree. Watch the number beside each open node fall, and what is on top when it reaches zero.

<figure data-figure="rebuild"></figure>

### Why the top is always the right parent

The writer finishes everything under one child before it starts the next. So the tokens right after a node belong to that node until its count is used up. The reader does the same: a new open node goes on top and stays above its parent until it is full. When a token arrives, the top is the last node opened that still misses a child, which is the node the writer was in.

Two slips are common. Stacking the children first to last while writing puts the last child on top, so the tree comes back mirrored; `typical-mixed` catches it. Recursion works in idea, but the `deep_chain` test has a path of 1000 nodes. In Python, 1000 nested calls reach the default recursion limit. A stack in a loop has no such limit.

### Cost

Each node goes on and off the writer's stack once, and gives one short token. The reader handles each token once. So both calls take O(n) time. The string holds n tokens and the stacks hold at most n nodes, so the space is O(n).
