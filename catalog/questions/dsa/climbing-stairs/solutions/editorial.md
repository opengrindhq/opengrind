## Recurse from the top

The last move onto step `n` is either a single step from step `n - 1`, or a double step from step `n - 2`. So the routes to step `n` are the routes to those two steps added together. Write that as a function and recurse, with one route to the ground and one to the first step as the base cases.

It is correct, and short to write. But the same smaller steps get counted again and again: the routes to step 3 are counted once for step 4 and again for step 5, and so on. The number of calls doubles with every step, so it takes O(2^n) time. It is far too slow at 45 steps, and it uses O(n) space for the recursion stack.

## Keep two counts

Notice that the count for a step depends only on the two steps just below it. So there is no need to recompute anything. Start with one route to the ground and one to the first step. Each move up, the new count is the sum of the last two, and the older one is dropped.

For `n = 5`, the counts go like this:

| Step | Routes |
|---|---|
| 0 (ground) | 1 |
| 1 | 1 |
| 2 | 1 + 1 = 2 |
| 3 | 2 + 1 = 3 |
| 4 | 3 + 2 = 5 |
| 5 | 5 + 3 = 8 |

The loop runs once for each step above the first, so the time is O(n). Only two counts are kept, so the extra space is O(1).
