## Each child takes the smallest cookie that fits

Take the children from the least demanding to the most. For each child, look through all the cookies that are still unused and pick the smallest one that is big enough. If there is one, the child is satisfied and the cookie is used up. If not, the child goes without.

This is correct, because a small cookie is the cheapest thing to spend on an easy child, and the big ones stay free for the harder children. It takes a full scan of the cookies for every child: O(n*m) time for n children and m cookies, and O(m) extra space for the used flags.

## Sort both lists and walk the cookies once

Sort the needs and the sizes. Keep a pointer to the least demanding child still waiting. Go through the cookies from smallest to largest. If the cookie is big enough for the waiting child, feed that child and move the pointer on. If not, the cookie is too small for every waiting child, since they all need at least as much, so skip it.

Each cookie is looked at once, and each child is fed at most once. The work is dominated by the sorting: O(n log n + m log m) time, and O(n + m) extra space for the sorted copies.

## Walkthrough on example 1

The needs are `[4, 9, 6]` and the sizes are `[5, 10, 2]`. Sorted, the needs are 4, 6, 9 and the sizes are 2, 5, 10.

| Cookie | Waiting child needs | Fits? | Result |
|---|---|---|---|
| 2 | 4 | no | skip |
| 5 | 4 | yes | 1 child fed, next waits for 6 |
| 10 | 6 | yes | 2 children fed, next waits for 9 |

The cookies run out with the child needing 9 still waiting. The answer is 2.
