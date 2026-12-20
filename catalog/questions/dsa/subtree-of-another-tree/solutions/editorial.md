## Compare at each node

A copy of `sub_root` can sit anywhere in `root`, and a matching value is not enough. A node of `root` can hold the right value while the nodes below it differ, or are missing.

Every copy has a top, and that top is some node of `root`. So try each node of `root` as a start: the node where a copy might begin. From a start, compare the two trees pair by pair. A pair is a node of each tree in the same place, reached by the same turns from the top. A place with no node is empty. A pair matches when both places are empty, or both hold a node with the same value. The start holds a copy when every pair matches, so stop at the first pair that differs.

The comparison keeps a list of pairs still to check, `waiting`. It begins with the start and the top of `sub_root`. Take the last pair off the list. If both places hold equal values, add the two left children as a pair, then the two right children. Empty children go on the list too. That is how a node against an empty place gets caught.

The starts come off a stack, `nodes`: the last node added is the first taken off. A start adds its children after its own check. The order doesn't matter, as long as every node gets its turn.

The picture below runs this on the second example. Watch start 6. Its value matches the top of `sub_root`, but the pair on its left does not: `sub_root` has 2 there, and `root` has nothing.

<figure data-figure="pairs"></figure>

**Why it is correct.** A copy must have a top, and every node of `root` is tried as one, so no copy is missed. From a start, every place of `sub_root`, empty or not, is paired with the same place under the start. So a start passes only when the shape and the values both agree.

**Two near misses** break the shortcuts. Checking only the top values says true on `values-only-trap`: the 2 in `root` has children 1 and 4, but `sub_root`'s 2 has 1 and 5. Letting a missing child count as a match says true on `missing-child-trap`. There the 4 in `root` has its child 1 on the left, and `sub_root`'s 4 has it on the right. The picture below runs that shortcut there: watch each empty place against a node get skipped.

<figure data-figure="missing-child"></figure>

**Time** is O(n · m), where n and m are the node counts of `root` and `sub_root`. There are n starts. Each one checks at most about 2m + 1 pairs before it stops: one per node of `sub_root`, plus the empty places just below them. Most starts stop at the first pair. The worst case is many starts that match deep down, as in a tree of equal values. At the limits that is a few million pair checks, which is fast.

**Space** is O(h + k), where h and k are the heights of `root` and `sub_root`, counted in levels. The right entry is taken first, so a left one waits while the right side is walked. So each list holds the two entries just added, plus at most one waiting left entry per level between the top and them. `waiting` adds pairs below a node of `sub_root`, so it holds k + 1 at most. `nodes` adds only children that exist, so it holds h at most. For trees that are one long chain, that is O(n + m).

A faster method writes both trees out in preorder, top first, then the left side, then the right, with a marker for every empty place and a separator between entries. A copy then shows up as a run inside the longer list, which a linear-time text search finds. At these limits the simple walk is enough.
