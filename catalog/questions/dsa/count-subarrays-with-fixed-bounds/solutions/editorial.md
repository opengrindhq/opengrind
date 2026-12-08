## Check every run

For each start position, extend the run one value at a time. Keep its smallest and largest value so far. Each time they equal `min_k` and `max_k`, count the run. This checks every run once, so it is O(n^2) time and O(1) space. With 100,000 values there are about five billion runs, so this is only fine for short lists.

## Track the last bad value and the last bounds in one scan

Look at a run that ends at position `r`. It is valid when two things hold:

- Every value in it lies between `min_k` and `max_k`. So the run starts after the last value outside the bounds.
- It contains `min_k` and `max_k`. So the run starts no later than the earlier of the last position of `min_k` and the last position of `max_k`.

So for each `r`, keep three positions while scanning: `bad`, the last out-of-range value, and `last_min` and `last_max`, the last places the two bounds appear. The number of valid starts for `r` is `min(last_min, last_max) - bad`, when that is positive. Add it to the total.

On the first example, `nums = [2, 2, 4, 3]` with bounds 2 and 4:

| `r` | Value | `bad` | `last_min` | `last_max` | Valid starts | Total |
|---|---|---|---|---|---|---|
| 0 | 2 | -1 | 0 | -1 | 0 | 0 |
| 1 | 2 | -1 | 1 | -1 | 0 | 0 |
| 2 | 4 | -1 | 1 | 2 | 2 | 2 |
| 3 | 3 | -1 | 1 | 2 | 2 | 4 |

The total is 4. The scan is O(n) time and O(1) space. The total can reach about five billion, so it needs a 64-bit integer.
