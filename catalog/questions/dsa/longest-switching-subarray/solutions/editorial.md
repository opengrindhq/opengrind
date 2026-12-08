## Try every start

Pick a start position, then keep extending the run while each new value fits the rule. A new value at position `i` must equal the value at `i - 2`, unless the run has only one value so far, since any two values always fit. Record the longest run, then try the next start. This is correct, but runs from nearby starts overlap, so the same work repeats. It takes O(n^2) time in the worst case and O(1) space.

## Grow the run or restart it

Scan left to right and keep the start of the current run. When the new value equals the value two places back, the run grows. When it doesn't, the run cannot include the new value, but the value just before it still pairs with the new value. So the next run starts one place before the mismatch. A run of two always fits, so this restart is always valid. Each value is looked at a constant number of times: O(n) time, O(1) space.

On the first example, `arr = [7, 2, 7, 2, 7, 9]`:

| Right | Value | Compare with two places back | Run start | Length |
|---|---|---|---|---|
| 1 | 2 | any two values fit | 0 | 2 |
| 2 | 7 | 7 = 7, grows | 0 | 3 |
| 3 | 2 | 2 = 2, grows | 0 | 4 |
| 4 | 7 | 7 = 7, grows | 0 | 5 |
| 5 | 9 | 9 is not 2, restart | 4 | 2 |

The longest run is 5.
