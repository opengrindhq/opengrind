## Try every subarray and every deletion

Pick a start and an end for the part, add up its values, then try removing each value in the part and keep the best sum. A part of one value cannot have a deletion, because nothing would remain. There are about n²/2 parts and each has up to n deletions, so the time is O(n³) and the space is O(1). For 100,000 values this is far too slow.

## Keep two running bests

Walk the array once and keep two values for the part that ends at the current position:

- `keep`: the best sum with nothing deleted. It extends the previous part, or starts fresh at the current value.
- `skip`: the best sum with one element deleted. Either the deletion happened earlier, so this extends the previous `skip`, or the current value is the one deleted, so the sum is the previous `keep`.

Each step takes the larger of the two candidates for `skip`, and the larger of extending or starting fresh for `keep`. The answer is the best of both values seen. Every step does a fixed amount of work, so the time is O(n) and the space is O(1).

Take `arr = [5, -3, 4, -6, 2]`:

| Value | keep | skip | best |
|---|---|---|---|
| 5 | 5 | none | 5 |
| -3 | 2 | 5 | 5 |
| 4 | 6 | 9 | 9 |
| -6 | 0 | 6 | 9 |
| 2 | 2 | 8 | 9 |

The answer is 9. At the 4, `skip` is 9: the 5 and the 4 remain after the -3 is deleted.
