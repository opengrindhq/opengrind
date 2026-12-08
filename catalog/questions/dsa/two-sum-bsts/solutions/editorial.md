## Search the second tree for each partner

Walk the first tree. For each value `v`, the partner that would make the target is `target - v`. Search the second tree for that number the way a binary search tree is searched: at each node, go left if the partner is smaller, right if it is larger, and stop on a match.

A search in a balanced tree of 5000 values takes about 13 steps, so the whole walk is fast. A lopsided tree can make each search run down all 5000 nodes, so the worst case is O(n * m) time, with O(h) space for the walk. At 5000 nodes per tree the walk still finishes in time on the largest tests, so this is correct at these limits, though it is not the best.

## Remember the first tree's values

Put every value of the first tree into a set. Then walk the second tree, and for each value `v` ask whether `target - v` is in the set. Each value has exactly one partner, so one lookup settles it.

Walking both trees touches each node once, so this takes O(n + m) time and O(n) space for the set. The search order of a binary search tree is not needed for this method.

Walking through example 1, `root1 = [2, 1, 3]` and `root2 = [5, 3, 6]` with `target = 9`:

- The set of the first tree holds 1, 2 and 3.
- The second tree's root is 5. Its partner would be 4, which is not in the set.
- Next is 6. Its partner is 3, which is in the set.

The answer is `true`.
