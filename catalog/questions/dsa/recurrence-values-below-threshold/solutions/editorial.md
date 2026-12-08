## Replay the prefix

Each generated value depends on the whole earlier array, so one way is to restart the rule at the first element for every position. That is correct, but position `i` takes `i + 1` steps, so all positions together take about `n^2 / 2` steps: O(n²) time and O(1) extra space. With 100,000 elements that is billions of steps, which is too slow.

## Carry the running value

Look at the rule again: `s[i]` depends only on `s[i-1]`, `a[i]`, `b` and `m`. So keep one number, the value before the current element, and update it once per element. Each element is used once, and each value that is at most `k` goes into the answer in order. That is O(n) time and O(1) extra space, apart from the output.

Walkthrough on the first example, `a = [2, 3, 1, 4]`, `b = 1`, `m = 7`, `k = 4`, with the running value starting at 0:

| i | a[i] | previous | a[i] * previous + b | s[i] | at most 4? |
|---|---|---|---|---|---|
| 0 | 2 | 0 | 1 | 1 | yes |
| 1 | 3 | 1 | 4 | 4 | yes |
| 2 | 1 | 4 | 5 | 5 | no |
| 3 | 4 | 5 | 21 | 0 | yes |

The kept values are 1, 4 and 0, so the answer is `[1, 4, 0]`. The last row is 21 reduced mod 7, which is 0.
