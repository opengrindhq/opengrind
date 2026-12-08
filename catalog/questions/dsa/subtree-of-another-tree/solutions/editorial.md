## Compare at each node

A copy of `sub_root` inside `root` must start at some node of `root`. So try every node as the start. For each start, compare the two trees together, pair by pair: the two top nodes, then their left children, then their right children. Stop with no at the first difference. If every pair matches, the start is a match, so return true. If no start matches, return false.

Walk through a small case: `root` has 8 at the top, with 5 on the left and 13 on the right. Under 5 are 3 and 6. The copy is `sub_root` = 5, 3, 6.

| Start | What the comparison finds | Result |
|---|---|---|
| 8 | 8 and 5 differ at the top, so stop at once. | no |
| 5 | 5 matches 5. Left 3 matches 3, and right 6 matches 6. Both ends are leaves. | yes |

The check treats a missing child as a match only when the other side is missing too. That keeps shape as part of the comparison.

Each comparison can cost up to the size of `sub_root`, and there are up to `n` starts, so the worst case is O(n · m) time. The explicit stacks use O(n + m) space. At these limits, 2000 and 1000 nodes, that is at most about two million pair checks, well inside the limit. A faster method exists, which writes both trees out as sequences and looks for one inside the other, but it is not needed here.
