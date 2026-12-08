## Try every split

Each operation takes a value from the left end or the right end. So the values taken are some prefix from the left and some suffix from the right. For each possible prefix, add suffixes one at a time and check whether the total is exactly `x`. Keep the smallest count that works.

Keep the two sides from overlapping, and stop an inner loop once its total passes `x`. With positive values, a longer suffix only adds more. This takes O(n²) time and O(n) space. At the limits it is too slow for the largest arrays, but it is a good first idea to say out loud.

## Longest middle block

Taking values off the ends leaves one block in the middle. Its sum must be the total minus `x`. The fewest operations is `n` minus the length of the longest block with that sum, so the job is to find the longest such block.

Every value is positive. So a window that grows on the right and shrinks on the left can find it in one pass: grow the window, and shrink from the left while its sum is over the target. When the sum equals the target, record the length.

On the first example, `nums = [4, 1, 2, 3, 6]` and `x = 9`, the target is 16 − 9 = 7:

| Add on right | Window | Sum | Action |
|---|---|---|---|
| 4 | 4 | 4 | keep |
| 1 | 4, 1 | 5 | keep |
| 2 | 4, 1, 2 | 7 | equals 7, best length 3 |
| 3 | 4, 1, 2, 3 | 10 | over 7, drop 4 and get 6 |
| 6 | 1, 2, 3, 6 | 12 | over 7, drop 1, 2 and 3, leaving 6 |

The best length is 3, so the answer is 5 − 3 = 2.

Each value enters and leaves the window once, so the time is O(n) and the space is O(1).
