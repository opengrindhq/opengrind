## Walk the tree and flip when the left child is wrong

Any node might need a flip, and flips high in the tree move everything below them. It is hard to see where to start.

The simplest way is to try every set of flips. Flipping a node with one child never changes the walk, so only nodes with two children count. A tree of 100 nodes can have 49 of those. That makes 2⁴⁹ sets, over 500 trillion, and each one needs a walk to check it.

### One node, one choice

Look at the root alone. The walk visits it first, so its value must be the first in the voyage. What can come second? Only one of its two children: the left one as the tree stands, or the right one after a flip.

The picture below puts both side by side for the fourth example, then asks the voyage.

<figure data-figure="one-choice"></figure>

The values are all different, so the voyage's next value can match one child at most. We never have to guess. The same holds at every node the walk reaches.

### Walk once, deciding as you go

So do the preorder walk itself, and keep a `position` in the voyage. At each node:

- Its value must equal `voyage[position]`. If not, stop: the answer is `[-1]`. If it does, move `position` on by one.
- If it has a left child, and that child is not the value now at `position`, flip the node and record it.
- Then walk the left side, and after it the right side.

The picture below runs this on the fourth example. Watch nodes 5, 6 and 2, the ones with children. The voyage decides each of them the moment the walk arrives.

<figure data-figure="match-walk"></figure>

A node with no left child needs no decision. The walk goes straight to its right child, or back up if it has none.

### When no flip helps

Sometimes the left child is wrong and the right child is wrong too, or missing. The code flips anyway, and the check at the very next node catches it. The picture below shows this on the tree `[1, 3, 2, null, null, 4]` with the voyage `1, 2, 3, 4`.

<figure data-figure="no-way"></figure>

Without that check, the code would return `[1, 2]` here, although the walk still doesn't match. That is why every node compares its own value first, and why a failed walk throws its flips away.

### Why this is the fewest flips

We flip a node only when leaving it alone would put a wrong value next. So every recorded flip is in every set of flips that works, and no set can be smaller. If the walk fails, each flip before it was forced, so no other set could have done better.

### Cost

**Time** is O(n), where n is the number of nodes. The walk reaches each node once, and each visit does a few comparisons and at most one swap. **Space** is O(h) for the calls still open, where h is the tree's height, plus the list of flips. Both are at most n, so it is O(n) at worst.
