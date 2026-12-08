## Sorted rows, taking the largest first

Sort `a` and `b`. Think of each element of `a` as a row. Within a row, the sums only fall as the partner moves down `b` from the largest. So each row's best remaining sum is its current top.

Keep one candidate per row: the row's current sum. Take the largest candidate and add it to the answer. Then push that row's next partner down, if there is one. Repeat `k` times.

It is correct because any unused combination lies in some row, and in that row it is at or below the row's top candidate. So the largest candidate is never beaten by an unused sum. Each row is visited in order from its top, so no combination is skipped.

Sorting costs `O(N log N)`. Then each of the `k` picks costs `O(log N)` against the candidates, which hold at most `N` entries. The whole method is `O(N log N + k log N)` time and `O(N)` space.

Walkthrough on Example 1: `a = [2, 9, 4]`, `b = [1, 6, 3]`, `k = 3`. Sorted, `a = [2, 4, 9]` and `b = [1, 3, 6]`. Every row starts at partner 6, so the candidates are `8`, `10` and `15`.

| Step | Take | Answer so far | Push next in that row |
|---|---|---|---|
| 1 | `15` (9 with 6) | `[15]` | 9 + 3 = `12` |
| 2 | `12` (9 with 3) | `[15, 12]` | 9 + 1 = `10` |
| 3 | `10` (4 with 6) | `[15, 12, 10]` | 4 + 3 = `7` |

The other `10`, from 9 with 1, is still waiting in its row. The answer is `[15, 12, 10]`.
