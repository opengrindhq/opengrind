## Build a mirror copy

Matching values are not enough. A tree can read the same from both ends on every level and still not be symmetric, because the missing children can fall in places that don't mirror each other.

The picture below runs that tempting idea on the test `same-side-children`, `[1, 2, 2, 3, null, 3, null]`. It reads each level's values and checks that they are the same backwards. Watch the bottom level, where the code drops the empty places.

<figure data-figure="level-gaps"></figure>

So we must compare places, not lists of values, and an empty place counts as a place.

The simplest correct way is to build the mirror. Make a copy of the tree with every node's two children swapped. The tree is symmetric exactly when it equals this copy. To compare them, walk both from the top, taking the same turns. Two empty places match. Two nodes match when their values are equal and the places below them match too.

The picture below compares the same tree with its copy.

<figure data-figure="copy-check"></figure>

**Time** is O(n) for n nodes: one visit each to build the copy, and at most one each to compare. **Space** is O(n) for the copy.

The copy is the waste. Its far left place holds whatever the tree has at its far right. So each check already compares two places of the same tree, and we can look at them directly.

## Compare the pairs

When the tree folds, each place on the left lands on one place on the right. Call the two a pair. The root lies on the fold, so the first pair is its two children.

Folding swaps left and right. So below a pair there are two more pairs:

- The **outer pair**: the left child of the left node, and the right child of the right node.
- The **inner pair**: the right child of the left node, and the left child of the right node.

A pair matches when both places are empty, or when the values are equal and the outer and inner pairs match. That rule calls itself, so the code is a short recursion.

The picture below runs it on the first example. Watch the arrow: it always joins two places at the same distance from the middle.

<figure data-figure="fold-pairs"></figure>

### Why nothing is missed

Every place on the left has exactly one partner on the right. The recursion reaches a pair whenever the pair above it holds two equal nodes. If the tree is not symmetric, take a highest pair that differs. Every pair above it is equal, so only another difference can stop the walk before it gets there. Either way the answer is false. If no pair differs, every place matched, and the answer is true.

Two mistakes come close:

- **Pairing left with left.** That asks whether the two sides are equal, not mirrored. On the test `all-twos-same-side`, `[1, 2, 2, 2, null, 2, null]`, it says true. But each bottom 2 lands on an empty place.
- **Calling any empty place a match.** An empty place matches only another empty place. On `same-side-children`, the outer pair is a 3 and an empty place, so the answer is false.

### Cost

**Time** is O(n). Each node is in one pair at most, and each pair takes constant work. **Space** is O(h), where h is the height of the tree, because one call stays open for each level. Nothing is copied.

Give this version in an interview. It is the mirror copy's check without the copy.
