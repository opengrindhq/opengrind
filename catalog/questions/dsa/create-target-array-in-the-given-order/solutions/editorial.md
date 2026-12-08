## Simulate the placements in order

The target starts empty. Read the pairs from left to right. For each pair, put the value at its position, and let the values from that position onward move one place to the right. After the last pair, the target is the answer.

Each placement can shift the values after it, so the order matters: a later pair can land in front of values placed earlier. Doing the placements exactly as stated gives the right result with no clever shortcut.

The shifts cost time. An insert can move up to n values, so the whole run takes O(n²) time. The space is O(n) for the target. At 100 values, the cost is at most a few thousand moves, which is fast.

## Walk through an example

Take `nums = [9, 4, 6, 2]` and `index = [0, 0, 1, 3]`.

| Pair | Insert | Target after |
|---|---|---|
| (9, 0) | 9 at position 0 | [9] |
| (4, 0) | 4 at position 0, 9 moves right | [4, 9] |
| (6, 1) | 6 at position 1, 9 moves right | [4, 6, 9] |
| (2, 3) | 2 at position 3, the end | [4, 6, 9, 2] |

The answer is `[4, 6, 9, 2]`.
