## Build every level

The rule tells us how to go down the tree, but we want one node that may be 50 levels deep. The simplest way is to build the levels one by one, then read position `k` of level `n`.

From each letter we write two: the same letter for the left child, then the opposite one for the right child.

The picture below builds the first example, `n = 4` and `k = 7`. Each step fills one more level.

<figure data-figure="build-levels"></figure>

This is correct, but every level is twice as long as the one above. Level 50 has over 562 trillion nodes, and we want one. That is O(2^n) time and O(2^n) space.

## Walk up to the root

In the last step above, look at the green node. Its letter came from its parent, and that parent's letter came from the parent above. **Only the nodes on the path to the root decide the answer.** The rest were never needed.

So start at position `k` of level `n` and climb. Every parent fills two positions on the level below: an odd one, then an even one. So `k` alone tells us two things:

- **Where the parent is.** Positions 7 and 8 both hang from position 4. In general the parent is at `(k + 1) / 2`, rounded down.
- **Which child this is.** An odd `k` is a left child, the same as its parent. An even `k` is a right child, the opposite.

We don't know any letter until we reach the root. But we can track how the answer compares with the node we stand on: the same, or the opposite. The code keeps this in `flipped`, which starts as false, for "the same". Each right child switches it.

The picture below climbs from the same green node. The numbers are now positions, because the letters are unknown. Watch the two boxes under the tree: they show what `flipped` says after each step.

<figure data-figure="walk-up"></figure>

The root is `M`. So "the same" means the answer is `M`, and "the opposite" means it is `F`. Two switches cancel out, so only one thing matters: whether the number of right children on the path is odd or even. An odd or even count like this is called parity.

### Why it's correct

Before the first step we stand on the node we were asked about, so "the same" is true. Leaving a left child changes nothing, because its parent has the same letter. Leaving a right child swaps "same" and "opposite". So what we track is true at every node on the path, and at the root we know the letter.

It is tempting to stop after one step: odd means `M`, even means `F`. On level 3, position 3, that gives `M`. Position 3 does have its parent's letter, but that parent is at position 2, which is `F`. The answer is `F`.

### Cost

Each step climbs one level, so there are `n - 1` steps, 49 at most. That is O(n) time. We keep only the level, the position and `flipped`, so it is O(1) space. The position can be as large as 2^49, so in C++ and Java it needs a 64-bit integer.
