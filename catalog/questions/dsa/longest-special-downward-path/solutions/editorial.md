## Walk up from every node

A downward path can start anywhere and end anywhere below. Long paths are what we want, but the longer a path is, the more likely its values repeat too often.

Every path has a bottom node, and there is only one way up from it. So take each node as the bottom and walk up toward the root, counting values. Stop when a value turns up a third time, or when a second value turns up twice. Going higher can't mend that, because the copies stay on the path.

The picture below does this for the first example. Blue is the longest special path that ends at each node.

<figure data-figure="walk-up"></figure>

Each walk also compares node counts when two lengths tie, so the last step turns `[9, 3]` into `[9, 2]`.

This is correct but slow. When the tree is one long line of 50,000 different values, every walk goes all the way to the root. That is over a billion steps: O(n × depth) time, where depth is the number of edges from the root. It uses O(n) space.

## One walk down with a window over the root path

Neighbouring nodes share almost the same way up. We can go down from the root once and keep what we know about the path.

For a node `v`, only one thing matters: the highest node its path can start from. Every length is positive, so the highest start gives the longest path down to `v`.

Two limits decide that start. The picture below finds one for node 3 and the other for node 4.

<figure data-figure="two-limits"></figure>

- **The triple limit.** For each value, find its third copy from the bottom. The path must start below the deepest of these.
- **The pair limit.** For each value there at least twice, find its second copy from the bottom. One of these may be on the path with its double, but not two. So the path must start below the second deepest.

Going down, a node only adds copies, so neither limit moves back up. The path from the start to `v` is a stretch of the root path whose two ends only move down. That is a **sliding window**.

A tree has branches, though. When the walk leaves a node, its value must come off the path, and both limits must go back to what they were. Going down, changing something and then undoing it on the way back is called **backtracking**.

The picture below makes the whole walk. Watch nodes 3 and 4: the start moves down to node 2, then back up to node 1 once node 3 is off the path.

<figure data-figure="one-walk"></figure>

### How the limits are kept

For each value, keep the depths of its copies on the path, in order. The second and third from the end of that list are the two we need. The second-latest copies of all repeated values go in a sorted set, where the second largest is the pair limit. Before a node changes the triple limit, save the old one, so leaving can restore it.

The length is a subtraction: how far `v` is from the root, minus how far the start is.

### Why it is correct

A path that starts below both limits has no value three times and at most one value twice. A path that starts at a limit or above it breaks one of the rules. So each node gets its longest special path, and the best of those is the answer.

Forgetting to undo is the mistake to watch for. In the first example, node 4 would still see the 30 of node 3. The path down to node 4 would then measure 6, not 9.

### Cost

Each node is entered once and left once, and each time makes a few changes to the sorted set. That is O(n log n) time. Python and JavaScript have no sorted set built in, so those versions keep a sorted list. It finds a place just as fast but shifts the items after it, which is quick in practice.

The space is O(n + the largest value). The walk uses its own stack, not recursion, because a tree 50,000 nodes deep would overflow the call stack.
