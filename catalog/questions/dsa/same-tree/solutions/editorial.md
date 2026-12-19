## Walk both trees level by level

Two trees can hold the same values and still differ, because a value sits in a different place. In the third example both trees hold 2 and 4, but the 4 is a right child in one and a left child in the other. So we compare places, not lists of values.

A place is found by the same turns from the top in both trees. Each place gives a pair: the node of `p` there and the node of `q` there. Either may be missing, and an empty place counts as a place too. The trees are the same when every pair agrees: both empty, or both there with equal values.

A queue of pairs walks every place. A queue is a line: pairs join at the back and leave from the front. It starts with the pair of tops. Take a pair off the front. If both are empty, there is nothing to compare, so skip it. If only one is empty, or the values differ, return false. Otherwise add the two left children as a pair, then the two right children. If the queue runs out, every pair agreed, so return true.

The picture below runs it on the test `missing-right-child`: `p = [10, 20, 30]` and `q = [10, 20]`. Each tree is drawn by places, and a box that says empty is a place with no node. Watch the right children: `p` has 30 there and `q` has nothing.

<figure data-figure="pair-queue"></figure>

It is correct because a place joins the queue as soon as the pair above it agrees. If the trees differ, take a highest place where they differ. Every pair above it agrees, so it does join the queue, and it is caught when it comes off.

The empty places are the trap. A walk that adds only children that exist, or that treats a missing node as a match, never compares 30 with the empty place. It says true on `missing-right-child`.

**Time** is O(n), where n is the number of nodes in the smaller tree. Each pair taken off with two nodes uses up one node of each tree and adds two pairs. **Space** is O(w), where w is the most nodes on one level of the smaller tree, because the queue holds pairs from at most two levels at once.

## Recurse on matching children

Two trees are the same when their tops match, their left subtrees are the same, and their right subtrees are the same. Each subtree is a smaller tree, so the same function answers it. An empty place ends it: two empty places are the same, and one empty place against a node is not.

This is a depth-first walk: it goes down one branch as far as it can before it tries the next. The picture below runs it on the same trees. Each call compares one pair, and each answer comes back up to the call that asked.

<figure data-figure="pair-check"></figure>

Watch the order. The calls go down the left side first, to the two empty pairs under 20, and only then ask about the right children. There `p` has 30 and `q` has nothing, so that call returns false, and the top passes it up.

The `and` in the code stops at the first false. Once a left pair fails, the right pair is never asked.

Compare left with left and right with right. Comparing a left child with a right child checks whether one tree is the mirror of the other. It fails the test `swapped-children`: `[1, 2, 3]` against `[1, 3, 2]`.

**Time** is O(n), where n is the number of nodes in the smaller tree. A call goes deeper only where both trees have a node. So there is one call per such node at most, plus one for each empty place just below. **Space** is O(h), where h is the height of the shorter tree, because one call stays open for each level of the branch being walked.

Both walks are linear. The recursion is shorter, and it is the one to write in an interview.
