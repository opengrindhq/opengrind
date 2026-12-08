## Scan from every start

For each position, count the 1s that follow it until a 0 or the end of the list. Keep the largest count. Every run begins at some position, so the largest count is the right answer. A long run is counted again from each of its positions, so the work can reach n²/2 steps on a list of all 1s. That is O(n²) time and O(1) space. With 100,000 entries this is too slow.

## Count the current run

Walk the list once with two numbers. `run` counts the 1s in the run you are in. `best` holds the longest run seen so far. Each 1 adds one to `run` and may raise `best`. Each 0 sets `run` back to zero, because the run is broken. This is O(n) time and O(1) space.

Walk the example `[0, 1, 1, 0, 1]`:

| Entry | run before | Action | run after | best |
|---|---|---|---|---|
| 0 | 0 | break the run | 0 | 0 |
| 1 | 0 | run grows | 1 | 1 |
| 1 | 1 | run grows | 2 | 2 |
| 0 | 2 | break the run | 0 | 2 |
| 1 | 0 | run grows | 1 | 2 |

The answer is 2. The last run of 1 is shorter than the best one, so it does not change the result.
