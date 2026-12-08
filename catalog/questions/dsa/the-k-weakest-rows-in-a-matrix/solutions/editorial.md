## Pick the weakest row k times

Each row's strength is its number of guards, so the simplest plan is to find the weakest row, record it, and repeat. Each round counts the guards in every row not yet picked, takes the lowest count (ties go to the lower index), and removes that row. After `k` rounds, the picks are the answer.

This is correct, but it counts the same rows again on every round: O(k·m·n) time, O(m) space.

## Count every row, then sort

Add up each row's cells to get its guard count. Then sort the row indices by count, with the index as the tie-break, and keep the first `k`.

Counting reads every cell, so this takes O(m·n) time for the counts and O(m log m) for the sort. It needs O(m) space.

## Binary search each row, then sort

Each row has its 1s first. So the count is the position of the first 0 (or the row length if there is none). Binary search finds that position in O(log n) steps, so counting all rows takes O(m·log n) time. The sort then costs O(m log m), and the total is O(m·log n + m·log m) time with O(m) space.

Take the first example, `mat = [[1, 0], [1, 1], [0, 0], [1, 1]]` with `k = 2`:

| Row | Cells | Guards (first 0) | Order |
|---|---|---|---|
| 0 | `1 0` | 1 | 2nd |
| 1 | `1 1` | 2 | 3rd |
| 2 | `0 0` | 0 | 1st |
| 3 | `1 1` | 2 | 4th |

Sorted by (count, index), the order is 2, 0, 1, 3. The first two are `[2, 0]`.

With at most 100 rows and 100 columns, even the first two methods are fast enough here. The search matters when the grid is much larger.
