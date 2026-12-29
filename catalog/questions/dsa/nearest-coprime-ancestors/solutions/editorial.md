## Climb to the root from every node

Each node has a whole line of ancestors, and any of them may be the first that is coprime with it. Nothing about the parent tells us how far up we must look.

The plain way is to look. First walk the tree from the root and note each node's parent. Then climb from each node and test one ancestor at a time. Two values are coprime when their greatest common divisor (gcd) is 1. The first ancestor that passes is the nearest, so the climb stops there.

The picture below does this on the first example. Each row of the grid is one climb. Watch how often the same few ancestors are tested again.

<figure data-figure="climb"></figure>

It is correct, but a climb can be as long as the tree is deep. Take a path of 100,000 nodes with 1 at the root and even values below. Every climb goes all the way up, about 5 billion tests in total. The time is O(n × depth), up to O(n²). The parents take O(n) space.

## Deepest node per value on the path

There may be 100,000 ancestors, but they hold at most 50 different values. That is the limit to use.

**Of all the ancestors with one value, only the deepest can be the nearest answer.** They all pass the test together or fail it together, and the deepest is the closest. The picture below shows it for node 4 of the first example.

<figure data-figure="one-per-value"></figure>

So keep a table with one cell for each value from 1 to 50. The cell holds the deepest node on the current path with that value, or -1. For a node with value `x`, look only at the cells of values coprime with `x`. Among the nodes found there, take the deepest.

### Keep the table true to the path

Walk the tree depth-first: go down one branch to its end, come back, then take the next. The nodes entered and not yet left are the path from the root to here. Those are the ancestors of the next node we enter.

Entering a node does three things. It finds the node's answer, saves what its cell held, and writes the node into that cell. Leaving a node puts the saved entry back.

In the picture below, watch the cell for value 2. Node 2 takes it from the root and gives it back when the walk leaves. Then node 5 finds the root there.

<figure data-figure="one-walk"></figure>

The code keeps its own stack, a pile of nodes still to visit. Recursion can run out of calls on a path of 100,000 nodes. Before a node's children, the code pushes `~v`, which is always negative. When that comes off the pile, all the children are done, and the walk leaves `v`.

### Near misses

**Never taking a node out.** The table then keeps nodes from branches the walk has finished. They can look deeper than any true ancestor. The picture below runs this on the same tree.

<figure data-figure="never-removed"></figure>

**Emptying the cell when leaving.** In the first example, the cell for 2 would be -1 after node 2, and node 5 would find nothing. The root still holds a 2 and is still on the path. So put the old entry back.

**Writing the node before looking.** 1 is coprime with 1. A node with value 1 would find itself.

### Cost

The coprime values for each `x` are worked out once, before the walk. The walk enters each node once and leaves it once. Entering reads at most 50 cells, so the time is O(50 × n), which is O(n). The table has 51 cells, and the lists for the nodes take O(n) space.
