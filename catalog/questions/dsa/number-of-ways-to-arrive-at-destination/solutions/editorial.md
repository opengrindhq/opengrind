## List every route

Walk every route from intersection 0 that never revisits an intersection. Keep the least total time and how many routes reach it. This is correct, because the answer is defined by those routes.

But the number of routes can grow exponentially with `n`. A network where every pair of intersections is joined has an enormous number of routes, so this is far too slow for 200 intersections.

## Shortest-path search that counts ties

Run a search from intersection 0 with a priority queue of tentative times. Each intersection keeps two things: its best time so far and the number of routes that reach it in that time.

When an intersection is taken off the queue, its time is final. Look at each road out of it:

- If the road gives a strictly quicker time to the neighbour, record that time and copy the count across. Earlier routes were slower, so they no longer count.
- If the road ties the neighbour's best time, add this count to the neighbour's count.
- Otherwise, do nothing.

On the first example, `n = 5` and the roads `0-1 (2)`, `0-2 (2)`, `1-3 (1)`, `2-3 (1)`, `3-4 (5)`:

| Intersection | Best time | Routes in that time |
|---|---|---|
| 0 | 0 | 1 |
| 1 | 2 | 1, from 0 |
| 2 | 2 | 1, from 0 |
| 3 | 3 | 1 from 1, then 1 more from 2, so 2 |
| 4 | 8 | 2, from 3 |

The answer is the count at intersection 4, which is 2.

Each road is looked at once from each end, and each intersection is queued once per improvement, so the time is O((n + m) log n) and the space is O(n + m).
