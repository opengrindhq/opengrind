## Try every split

Pick the root of a range of leaves by choosing where it splits. Solve the left part and the right part the same way. The root costs the largest leaf on the left times the largest leaf on the right. Try every split point and keep the cheapest. This finds the best tree, but every range is solved again each time it appears under a different split, and the number of tree shapes grows very fast. It is hopeless at 40 leaves.

## Dynamic programming over ranges

Store the best cost for each range of leaves, from `i` to `j`, in a table. A range with one leaf costs nothing. For a longer range, try each split point `k`, and add the two parts' costs and the product of the largest leaf in each part. Every range is solved once. With at most 40 leaves this is about 40 cubed steps, so it is fast enough. The time is O(n^3) and the space is O(n^2).

## Decreasing stack

Walk the leaves once, keeping a stack of the leaves still waiting, in decreasing order. Start with a huge sentinel at the bottom. When a new leaf is at least as large as the top leaf, the top leaf is smaller than both its neighbors (the one below it in the stack and the new leaf), so it can be joined now. Pay its value times the smaller of those two neighbors, pop it, and repeat. Then push the new leaf. At the end, join what is left from the right: each remaining leaf is paid with the one below it.

On the second example, `arr = [7, 1, 9, 2]`:

| Step | What happens | Cost | Stack after (bottom to top, sentinel left out) |
|---|---|---|---|
| Read 7 | Pushed | 0 | 7 |
| Read 1 | Pushed | 0 | 7, 1 |
| Read 9 | 1 is popped, smaller neighbor is 7 | 1 × 7 = 7 | 7 |
| Read 9 | 7 is popped, the neighbors are the sentinel and 9 | 7 × 9 = 63 | empty, then 9 pushed |
| Read 2 | Pushed | 0 | 9, 2 |
| End | 2 is joined with 9 | 2 × 9 = 18 | 9 |

The total is 7 + 63 + 18 = 88. Each leaf enters and leaves the stack once, so the time is O(n) and the space is O(n).
