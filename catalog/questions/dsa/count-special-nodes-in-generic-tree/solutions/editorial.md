## Check every path on its own

Whether a node is special depends on every value above it, and the list doesn't show what is above what. So first we rebuild the tree.

The list mixes two kinds of numbers: values, and numbers of children. After the root's value, each node gives its number of children, and that tells us how many values come next. We number the nodes in the order the list gives them, and note each child's parent.

The picture below reads an example. Watch the orange box in the list: it is always a number of children, never a value.

<figure data-figure="read-list"></figure>

Now take one node at a time. Climb from parent to parent until the root, and collect the values. If the path has as many different values as it has nodes, nothing repeats, so the node is special.

<figure data-figure="check-paths"></figure>

This is correct, because every node has exactly one path to the root and we check all of it. But the same nodes are read again and again. The six paths here hold 13 nodes in total, for a tree of 6. In a chain of 100,000 nodes, the climbs add up to about 5 billion steps. That is O(n²) time in the worst case, and O(n) space.

## Depth-first walk with a set of the path

A child's path is its parent's path plus one value. So we don't have to climb. We can carry the values with us as we walk down.

Keep them in a set, a collection that can tell at once whether it holds a value. At each node there are two cases:

- **The value is not in the set.** The node is special. Count it, add its value, and visit its children.
- **The value is already in the set.** The node is not special. Neither is any node below it, because their paths hold the same two equal values. Skip the whole branch.

When everything below a node is done, take its value out of the set. The set then holds the current path again, and nothing from branches we have left.

Going down one branch to its end before trying the next is called depth-first search. The code keeps the work left on a stack, a pile where the last item put on is taken first. Under a node's children it puts a note to leave that node, so the note comes up after all of them. In the code the note is `~item`, a negative number, which no real node has.

Watch the value 8 in the picture below. It goes in at node 2 and comes out again, so node 4 can count its own 8.

<figure data-figure="one-walk"></figure>

### Why the value must come out

Without that step, the set holds every value seen anywhere in the tree. On `encoding = [1, 2, 2, 2, 0, 0]`, the root 1 has two children, both 2. Both are special, but the second one finds the first one's 2.

<figure data-figure="never-taken-out"></figure>

A second near-miss compares a node with its parent only. On the chain 5, 4, 5, 6 no node equals its parent, so that check counts all four. The answer is 2: the second 5 repeats the root, and the 6 is below it.

### Cost

Reading the list touches each number once. The walk enters each node at most once and leaves it at most once. Each visit takes constant time on average, with one look in the set. So the time is O(n).

The tree, the stack and the set each hold at most a few entries for each node, so the space is O(n).

A recursive walk works the same way. But a chain of 100,000 nodes needs 100,000 nested calls, more than many languages allow by default. That is why the code keeps its own stack.
