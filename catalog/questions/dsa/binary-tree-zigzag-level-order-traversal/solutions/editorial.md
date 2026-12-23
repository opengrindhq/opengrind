## Level by level with a queue, reversing every other level

A zigzag asks for two things at once. We must find each level's nodes, and we must write every other level backwards. The trouble starts when the second job disturbs the first.

A slow plan keeps them apart by starting again each time. Walk the whole tree once for each level, and keep only the values at that depth. It is correct, but a chain of 2000 nodes has 2000 levels, so it makes about 4 million node visits to return 2000 values.

We can find each level from the one before it. Every node below the root is a child of a node one level up. So keep the current level in a list, `level`, with its nodes from left to right. Read them in that order, and add each node's left child, then its right one, to `next_level`. That list is the next level, already left to right.

This is breadth-first search, or BFS: finish one level before starting the next. The nodes waiting in line form a queue, where the first one added is the first one read. Here two lists do that job.

Now the zigzag. The direction only matters when we write a level's values. So copy the values into their own list, `values`, and reverse that copy on a right-to-left turn. The nodes stay where they are. A flag, `left_to_right`, switches after every level.

The picture below runs this on the fourth example. Watch the second level. Its values are written 9, 2, yet node 2 is still asked for its children first. So `next_level` reads 7, 1, 4, as the tree does.

<figure data-figure="zigzag"></figure>

### Why the nodes must stay in order

It is tempting to reverse `level` itself and read the values from it. The second level then comes out right, which hides the mistake. But the children are gathered from the reversed nodes, so the next level starts out of order. The picture below shows it on the same tree.

<figure data-figure="nodes-turned"></figure>

The first example does not catch this. There, only one node on the second level has children, so their order can't change. When you test your code, use a tree where both nodes on the second level have children.

### Why it's correct

The root alone is in left-to-right order. If one level is in order, the next is too: the parents are read left to right, and each adds its left child first. Reversing a copy never touches `level`, so this holds all the way down. Each level is then written either as it stands or exactly backwards.

The flag must start as true. If it starts as false, every level with two or more values comes out backwards. The tree 6, with children 2 and 8, catches that: its second level must be `[8, 2]`.

### Cost

Each node joins one level and is read from it a fixed number of times. Each value is reversed at most once. So the time is O(n) for `n` nodes.

The answer holds all `n` values, so the space is O(n). Besides the answer, we hold at most two levels at a time.
