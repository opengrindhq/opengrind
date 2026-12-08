## Try every starting number

For each starting number, add the numbers after it one at a time until the sum reaches the target, and keep the shortest run found. This is correct, but for each start it may scan the rest of the list. On 100,000 numbers that is about five billion additions in the worst case, so it is O(n²) time and O(1) space.

## Sliding window over the numbers

Move a right end along the list and add each number to a running sum. While the sum reaches the target, record the window length, then move the left end forward and take its number out of the sum.

Every number is positive, so the sum rises as the right end moves and falls as the left end moves. Once a window reaches the target, any longer window with the same right end is not worth looking at, so the left end moves forward to look for a shorter one. The right end never moves back.

Walk through `target = 5` and `nums = [2, 1, 3, 2]`:

| Right end adds | Running sum | What happens |
|---|---|---|
| 2 | 2 | Below 5. The window is `[2]`. |
| 1 | 3 | Below 5. The window is `[2, 1]`. |
| 3 | 6 | Reaches 5. Record length 3 for `[2, 1, 3]`. Drop 2, and the sum is 4, so the left end stops. |
| 2 | 6 | Reaches 5. Window `[1, 3, 2]` has length 3, no better. Drop 1, and the sum is 5, which still reaches 5. Record length 2 for `[3, 2]`. Drop 3, and the sum is 2. |

The shortest run is `[3, 2]`, so the answer is 2. Each number enters the window once and leaves at most once: O(n) time and O(1) space.
