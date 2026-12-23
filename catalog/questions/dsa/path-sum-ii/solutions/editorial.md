## Search from the root for each leaf

Adding up a path is easy. The hard part is knowing its values: a node links down to its children, never up to its parent. Standing on a leaf, you can't see how you got there.

The direct way is to find each path on its own. Collect the leaves first. Then, for each leaf, search the tree from the root until you reach it, and keep the values on the way down. Add them up and compare with the target.

The picture below does this on the fourth example. Blue is the path to the leaf, and grey is what the search looked at for nothing.

<figure data-figure="per-leaf"></figure>

This is correct, because every leaf gets its own path. But each search starts from nothing. Paths to nearby leaves share most of their nodes, and we find those again every time.

A tree of `n` = 5,000 nodes can have 2,500 leaves, so there can be millions of looks. Each look also copies the path so far, up to `h` values, where `h` is the height of the tree. That is O(n² × h) time in the worst case. The leaves and the copies waiting on the stack take O(n + h²) space.

## Walk down with one running list

Go down the tree and keep a list of the values you pass. While you are inside a node, that list is exactly the path to it. To move to another branch, you don't start again. You step back up, and take off the last value.

So one walk and one list cover every path. Entering a node adds its value to the end of the list and to a running total. Leaving it takes the value off both. At a leaf, compare the total with the target.

To know when to leave a node, keep a stack of steps still to do. Entering a node stacks three steps at most: leave this node, enter its right child, enter its left child. The last one stacked is done first. So everything below a node is finished before its leave step comes up.

The picture below runs it on the same tree. Watch the path grow and shrink.

<figure data-figure="one-path"></figure>

Going all the way down one branch before the next is depth-first search. Undoing each choice on the way back is backtracking.

### Why it's correct

Every node is entered once, so every leaf is checked once. Every value added on the way in is removed on the way out. So the list at a leaf holds that leaf's path and nothing else.

Four slips break this:

- **Checking a node that has children.** On `inner-hit-trap`, a root of 3 with one child of 3 and target 3, the root alone matches. It is not a leaf, so the answer is empty.
- **Stopping at the first match.** On `two-answers`, a root of 4 with two leaves of 2 and target 6, both paths count.
- **Storing the list itself.** The walk goes on changing that list, and by the end it is empty. Store a copy.
- **Giving up once the total passes the target.** Values can be negative, so a path can come back down. In the picture, 5 + 3 is above 5, and the leaf -3 still makes it match.

### Cost

Each node is entered once and left once, with constant work each time. Only the matching paths are copied. So the time is O(n) plus the total length of the answers.

The list holds one value per level. The stack holds at most two entries per level: a node to leave, and a right child to enter. That is O(h) space, besides the answers. On a tree that is one long chain, `h` equals `n`, and the explicit stack avoids running out of recursion there.
