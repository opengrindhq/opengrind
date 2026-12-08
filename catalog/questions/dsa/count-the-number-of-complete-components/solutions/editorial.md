## Join vertices, then count each group

First find the groups. Start with every vertex in its own group. For each link, merge the groups of its two ends, so that vertices which can reach each other end up in the same group. Keep the size of each group as you merge.

Next, count the links in each group. Every link belongs to exactly one group, so add one to the count for the group of each link's first end. Then, for each group of size `k`, the group is complete exactly when its link count is `k × (k - 1) / 2`. A complete group needs that many links, and since no pair is linked twice, a group with that many links must have every pair linked.

A lone vertex has size 1 and needs 0 links, so it is complete, as the statement says.

Merging with a size-aware parent array, and with path shortening when looking up a group, makes each step almost constant time. The whole job costs about O(n + e) time for `e` links, and O(n) space.

Walk through `n = 5` with links `0-1`, `1-2`, `0-2` and `3-4`.

- Link 0-1 merges {0} and {1} into {0, 1}. Link 1-2 merges in {2}, giving {0, 1, 2}. Link 0-2 joins two vertices already in the same group, so nothing changes. Link 3-4 gives {3, 4}.
- The group {0, 1, 2} has size 3 and 3 links. A complete group of three needs 3, so it counts.
- The group {3, 4} has size 2 and 1 link. A complete group of two needs 1, so it counts.

The answer is 2.
