## Try every run

A run is a starting number and a length. For each start, add the numbers one at a time, going round the ring, and keep the best total. Every run gets checked, so the answer is right. With 30,000 numbers there are about 9 × 10^8 runs to add up: O(n²) time, O(1) space.

## Best straight run, and the rest of the ring

Split the runs into two kinds.

A run that does not wrap is a run of the list as it stands. One running scan finds the best one.

A run that wraps around the end is the whole ring minus one run in the middle. Its total is the ring total minus that middle run. To make it as large as possible, remove the smallest middle run. A second running scan finds the smallest run, the same way the first finds the largest.

If every number is negative, the smallest run is the whole ring, and taking it away leaves nothing. An empty run is not allowed, so the answer is the best single number. Otherwise the answer is the larger of the two cases.

Walk through example 1, `nums = [4, -1, 2, -7, 3]`, whose total is 1:

| Number | Best straight run ending here | Best straight run so far | Smallest run ending here | Smallest run so far |
|---|---|---|---|---|
| 4 | 4 | 4 | 4 | 4 |
| -1 | 3 | 4 | -1 | -1 |
| 2 | 5 | 5 | 1 | -1 |
| -7 | -2 | 5 | -7 | -7 |
| 3 | 3 | 5 | -4 | -7 |

The best straight run is 5. The best wrapping run is 1 − (−7) = 8, which is the run 3, 4, −1, 2 across the join. The answer is 8.

Each number costs constant work, so this is O(n) time and O(1) space.
