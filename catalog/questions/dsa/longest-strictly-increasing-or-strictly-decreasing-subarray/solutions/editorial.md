## Check every subarray

Any stretch of neighbouring entries is a candidate. For each start and each end, test whether the stretch is a steady climb or a steady drop, and keep the longest one that passes. A single entry always passes.

There are about n²/2 stretches, and checking one takes up to n steps, so the time is O(n³). The space is O(1). At the limit of 50 entries that is only a few tens of thousands of steps, so this brute force is fast enough here.

## Track both run lengths in one pass

Walk the list once. At each entry keep two counts: the length of the steady climb that ends here, and the length of the steady drop that ends here. Compare the entry with the one before it:

- Larger: the climb grows by one, and the drop starts again at 1.
- Smaller: the drop grows by one, and the climb starts again at 1.
- Equal: both start again at 1.

Keep the largest count seen. On `[7, 3, 5, 8, 2]`:

| Entry | Climb ending here | Drop ending here | Best so far |
|---|---|---|---|
| 7 | 1 | 1 | 1 |
| 3 (smaller) | 1 | 2 | 2 |
| 5 (larger) | 2 | 1 | 2 |
| 8 (larger) | 3 | 1 | 3 |
| 2 (smaller) | 1 | 2 | 3 |

Each entry is handled once, so the time is O(n) and the space is O(1).
