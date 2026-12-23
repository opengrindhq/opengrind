## Carry the path down

A path is finished only at a leaf. By then we have walked past every node above it, and a node has no link back up. So we must bring the path along on the way down.

The simplest way is to hand it over. Each node receives its parent's path, adds an arrow and its own value, and hands the result to each child. A node with no children saves its path instead.

In the picture below, the text on each line is the path handed down it.

<figure data-figure="carry"></figure>

The left branch can't disturb the right one, because every node writes a new string. Nothing ever has to be cleaned up.

Check both children before calling a node a leaf. Node 2 has only one child, so it looks half finished, but no path ends there. Code that stops at any missing child returns `5->2` in place of `5->2->8`. The test `single-child-middle` catches this too.

### Cost

Every node writes out its whole path again. With `n` nodes, and `h` nodes on the longest path, that is O(n × h) time. In a chain of 100 nodes, the last node alone writes 100 values, and all of them together write 5,050.

While we stand at the lowest node, every node above it still holds its own string. That is up to `h` strings of up to `h` values, so O(h²) space besides the answer.

## Walk once with one shared list

A child's path is its parent's path plus one value. So why write the rest again? Keep one list that every node shares, and let each node add only its own value.

The picture below tries exactly that. Watch the list when we reach the right branch.

<figure data-figure="never-remove"></figure>

The first path is right and the second is wrong. When we came back up from the left branch, we left 2 and 8, but the list kept them.

So each node cleans up after itself. It adds its value when we enter it. When everything below it is finished, it removes that value.

<figure data-figure="shared-list"></figure>

Adding a choice, exploring everything below it, then taking it back is called backtracking.

### Why it's correct

A node removes what it added, and so does every node below it. So when a branch is finished, the list is just as it was before we went in. The next branch starts from the same list as the first one did.

That means the list always holds the values from the root to the node we are at, in order. At a leaf, that is exactly one path. The walk enters each leaf once, so every path is saved once.

The join must copy the values into a new string. If you save the list itself, it is empty by the end, since every value has been removed.

Leaving out the removal is the usual slip. On `fork-at-root` it returns `2->1->3` where the answer is `2->3`.

### Cost

Each node adds one value and removes one value. Only a leaf writes out a whole path, up to `h` values long. So the time is O(n × h) in the worst case, when there are many leaves far down. In the chain of 100 nodes, there is one leaf, so only one path is written.

The shared list and the recursion are each at most `h` deep. So the space is O(h) besides the answer.
