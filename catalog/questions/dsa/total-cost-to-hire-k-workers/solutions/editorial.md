## Keep the cheapest candidates at each end in heaps

Only the workers at the two ends of the line can be hired. Keep the first `candidates` available workers in one heap, and the last `candidates` in another. Each heap orders its workers by cost, then by position, so its top is the cheapest and earliest worker at that end.

For each session, compare the two tops and hire the smaller. Add its cost to the total. The end it came from now has one fewer candidate, so bring in the next worker from that same end, if any workers remain in the middle.

When the two groups meet, every remaining worker is already in one of them. Then the same rule chooses from all of them, so no special case is needed. The overlap rule the statement describes falls out of this method.

Each session is a few heap operations, so the whole method takes O(n log n) time with O(n) space. The total can reach about 10^10, so use a 64-bit integer.

On the first example, `costs = [9, 3, 8, 6, 4, 7]`, `k = 2`, `candidates = 2`:

| Session | Left group (first 2) | Right group (last 2) | Hired | Cost |
|---|---|---|---|---|
| 1 | 9, 3 | 4, 7 | the 3 at position 1 | 3 |
| 2 | 9, 8 | 4, 7 | the 4 at position 4 | 4 |

The total is 3 + 4 = 7.
