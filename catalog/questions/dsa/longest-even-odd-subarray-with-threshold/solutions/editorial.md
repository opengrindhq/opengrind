## Try every start

Every stretch begins at some position. For each position whose number is even and at most the cap, walk right. Keep going while the next number is at most the cap and differs in parity from the one before it. Stop at the first break. The longest walk is the answer.

This is correct and simple. With at most 100 numbers it is fast enough, but it can check about n² steps, so it takes O(n²) time and O(1) space.

## Extend or restart in one pass

Keep one running count, `run`, for the stretch that ends at the current number. Read the numbers from left to right:

- A number over the cap ends every stretch, so set `run` to 0.
- If `run` is positive and this number differs in parity from the one before it, the stretch grows by 1.
- Otherwise, if this number is even, a new stretch starts here, so set `run` to 1.
- Otherwise set `run` to 0.

Keep the largest `run` seen so far. This takes one pass: O(n) time and O(1) space.

Walk through `[4, 7, 6, 9, 2]` with a cap of 8:

| Index | Number | What happens | run | best |
|---|---|---|---|---|
| 0 | 4 | Even, so a stretch starts | 1 | 1 |
| 1 | 7 | Parity differs, so it grows | 2 | 2 |
| 2 | 6 | Parity differs, so it grows | 3 | 3 |
| 3 | 9 | Over the cap, so it resets | 0 | 3 |
| 4 | 2 | Even, so a new stretch starts | 1 | 3 |

The answer is 3.
