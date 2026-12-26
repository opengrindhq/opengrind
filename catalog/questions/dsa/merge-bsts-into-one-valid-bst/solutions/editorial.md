## Join every match, then check once

There are many trees and many leaves, and it looks as if the order of the moves matters.

Start by just playing the moves. Take a leaf, search the whole list for a root with the same value, and make the move. With 50,000 trees, there can be 50,000 moves. Each search can read 50,000 roots, so that is about 2.5 billion looks.

The search is the slow part. A hash map from each root value to its tree answers it in one look.

The map also shows that there is nothing to choose. **No two roots are equal, so a leaf can match only one tree.** If two leaves match one root, the answer is null, as a picture below shows. Otherwise each tree has at most one leaf to hang at. "Hang" here means that the tree takes the leaf's place.

One root must match no leaf. Its tree can never hang anywhere, so it is the top tree. The picture below runs the test `tree-order-trap`. Watch which root is left over: it isn't the first in the list.

<figure data-figure="match-roots"></figure>

The code keeps the leaf and gives it the children of the matching root. The values are equal, so the result is the same.

### Check the order once

Every match was correct, but the joined tree can still be wrong. A match compares two equal values. It says nothing about the nodes above them.

Checking each node against its own children isn't enough either. The picture below runs that idea on `ancestor-violation`.

<figure data-figure="parent-only"></figure>

An in-order traversal fixes this. It is a walk that reads a node's left side, then the node, then its right side. In a valid tree, each value is larger than the one before.

<figure data-figure="walk-finds-it"></figure>

Here is the same walk on the first joined tree, which passes.

<figure data-figure="walk"></figure>

### Why it's correct

If the values only go up, a node is larger than everything read before it. That includes its whole left side. It is smaller than everything read after it, which includes its whole right side. So each node is right for all its ancestors, not just its parent.

### Lists that can't be joined

If two leaves match the same root, one of them is left behind. The code returns null when a root is matched twice.

<figure data-figure="two-takers"></figure>

The walk would find that repeated value too, since the values would stop going up. This check only stops earlier.

If no root is left over, as in `pointing-pair`, there is no top tree. If two are left over, as in `two-roots-no-link`, they can never meet. Both give null.

One case is harder to see. In `detached-loop`, exactly one root is left over, but the other trees are not under it.

<figure data-figure="loop-apart"></figure>

So the code counts the nodes the walk reads. Each move turns a leaf and a root into one node. With `n` trees there are `n - 1` moves, so the count must be all the nodes minus `n - 1`. Here that is 5 − 2 = 3, but the walk reads 1.

### Cost

Each tree has at most three nodes. Each node is looked up once and read once, so the time is O(n) for `n` trees. The map, the matches and the walk's stack take O(n) space.

The joined tree can be 50,000 levels deep. So the walk keeps its own stack, because a recursive one could overflow the call stack.
