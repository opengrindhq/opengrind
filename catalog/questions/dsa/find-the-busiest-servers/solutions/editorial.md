## Check servers one by one

For each request, start at its preferred server `i % k` and walk the ring one step at a time. Give the request to the first server that is free at its arrival time, meaning its finish time is at most the arrival time. If every server is busy, drop the request. This follows the statement exactly, so the answer is right.

It is slow because a crowded ring makes every request walk past many servers. Time is `O(n * k)` and space is `O(k)`. It is too slow for the largest inputs, such as the every-server-busy test, with 50,000 servers and 100,000 requests.

## Free-server counter and a heap of finish times

Each request needs two answers: which servers have finished by its arrival, and which free server comes first at or after its preferred number. Get both without walking the ring.

Keep a min-heap of busy servers, ordered by finish time. Before each request, pop every entry whose finish time is at most the arrival time, and mark that server free. Keep a counter over server numbers that holds a 1 for each free server. A prefix count tells how many free servers sit below the preferred number. If free servers exist at or after the preferred number, take the first of them. Otherwise wrap and take the lowest free server. Mark the chosen server busy and push its new finish time.

This makes the same choice as the rule, found quickly. Each request costs one heap operation and a few counter steps, each logarithmic in `k`. Time is `O(n log k)` and space is `O(k)`.

Walkthrough of Example 1 (`k` = 2, arrival [1, 2, 4, 5, 6], load [3, 3, 1, 2, 1]):

| Request | Arrival | Free before the pick | Preferred | Taken by | Finish |
|---|---|---|---|---|---|
| 0 | 1 | 0, 1 | 0 | server 0 | 4 |
| 1 | 2 | 1 | 1 | server 1 | 5 |
| 2 | 4 | 0 | 0 | server 0 | 5 |
| 3 | 5 | 0, 1 | 1 | server 1 | 7 |
| 4 | 6 | 0 | 0 | server 0 | 7 |

Server 0 takes requests 0, 2 and 4, three in all. Server 1 takes requests 1 and 3, two in all. The answer is [0].
