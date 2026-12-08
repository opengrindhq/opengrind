## Scan forward from each node

For each node, walk the nodes after it and stop at the first value that is strictly larger. If none is found, the answer is 0. This is correct, because it checks the definition directly. It is O(n^2) time in the worst case: on a list whose values only fall, every node scans to the end, about 5 × 10^7 comparisons at 10^4 nodes. That fits within these limits, so it is a fair first answer, but it is not the optimal one.

## Keep waiting positions on a stack

Walk the list once. Keep a stack of positions that are still waiting for a larger value, with the smaller values near the top. When a new value arrives, it is the next greater value for every waiting position whose value is smaller than it. Those positions are always at the top, so pop them and record the new value. Then push the new position, since it is now waiting itself. Any position still on the stack at the end has no larger value after it, so its answer stays 0.

On example 1, `[3, 1, 5, 2]`:

| Read | Waiting (values) | Settled |
|---|---|---|
| 3 | 3 | |
| 1 | 3, 1 | |
| 5 | 5 | 1 gets 5, 3 gets 5 |
| 2 | 5, 2 | |

At the end, 5 and 2 are still waiting, so they get 0. The answer is `[5, 5, 0, 0]`.

Each position is pushed once and popped at most once, so the time is O(n) and the stack takes O(n) space.
