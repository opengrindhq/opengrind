## Sum each run directly

For each position, add up the entries the key points to. A positive key takes the next `k` entries, a negative key takes the previous `|k|`, and both wrap around the end of the list. A zero key gives zero.

This is correct. Each position costs up to `|k|` additions, so O(n × |k|) time and O(n) space. Here `n` is at most 100 and `|k|` is less than `n`, so the work is at most about ten thousand additions. The limits allow it, so this is a fine answer.

## Slide the run along the circle

Neighbouring runs share almost all their entries. Moving from one position to the next, the entry at the left end of the run drops out, and the entry just past the right end joins. Keep one running total and update it with those two changes.

Start from the first run, computed directly. Then for each position, record the total, adjust it by the entry that joins minus the entry that leaves, and move on. Each position costs a constant amount of work, so O(n) time and O(n) space for the answer.

Walk-through with `code = [2, 8, 6, 1, 5]` and `k = 2`:

| Position | Run | Total | Change to reach the next |
|---|---|---|---|
| 0 | 8, 6 | 14 | remove 8, add 1 |
| 1 | 6, 1 | 7 | remove 6, add 5 |
| 2 | 1, 5 | 6 | remove 1, add 2 |
| 3 | 5, 2 | 7 | remove 5, add 8 |
| 4 | 2, 8 | 10 | done |

The totals are `[14, 7, 6, 7, 10]`.
