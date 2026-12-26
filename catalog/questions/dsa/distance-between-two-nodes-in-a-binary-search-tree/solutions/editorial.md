Going from one node to the other can mean going up, then down. The links only go down, and nothing tells you where to turn.

## Walk down together, then count steps

### The plain way

Call the two values you are given the **keys**. Search the whole tree for each key and write down the path from the root to it. The two paths start out the same. Drop the shared start, and count the steps that are left. This is correct, but each search may look at all `n` nodes before it finds its key. That is O(n) time, and O(n) space for the paths and the search.

It also ignores what makes this tree special: smaller values are on a node's left, larger ones on its right.

### Where the paths part

One comparison tells you which side of a node a key is on. So we don't need to search, and we don't need to store a path.

Call the smaller key `low` and the larger key `high`. If a node is larger than both, both keys are on its left. If it is smaller than both, both are on its right. Either way, the two paths take the same step, so follow it. The first node that lies from `low` to `high`, both ends included, is the **split point**: the paths from the root part there.

It is also called the lowest common ancestor of the two keys: the lowest node with both keys at or below it.

Then walk from the split point to `low`, and again from the split point to `high`. Every step adds one.

The picture below runs this on the second example. Watch which nodes are crossed out before the counting starts.

<figure data-figure="part-then-count"></figure>

### Why the count is right

Above the split point, both keys are on the same side of every node. The path between them never leaves that side, so none of those steps belong to it.

At the split point there are two cases. If its value is strictly between the keys, `low` is on the left and `high` on the right, so the path must go through it. If it equals one key, that walk takes no steps, and the other walk is the whole path. On `root-and-child`, the keys are 4 and 5 and the root is 4. The walks take 0 and 2 steps, and the answer is 2.

That second case is why the range includes both ends. A check for strictly between goes past the root on that test, and falls off the bottom of the tree.

### Why not count from the root?

It is tempting to add the two depths, the steps from the root to each key. The picture below tries it on the same keys.

<figure data-figure="count-from-root"></figure>

Any step above the split point is counted twice, though the path never uses it. The idea works only when the root is the split point. That is true in the first and third examples, so they don't catch it. The second one does, and so does `same-side-pair`.

### Cost

The walk to the split point and the two walks below it each go down the tree once. That is O(h) time, where `h` is the height of the tree. On a balanced tree, `h` is about log n. On a tree that is one long chain, it is close to n, so the worst case is no faster than the plain way. A few variables are all we keep, so the space is O(1).

The number of steps is already the answer. The task counts the nodes strictly between the two and adds one. A path with 2 nodes between its ends has 3 steps.
