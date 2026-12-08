Each row of `oxygen` holds three readings for one subject, one reading per round. The matrix has one row per subject.

Work out each subject's score like this:

1. A reading outside the range 1 to 100 inclusive counts as 0. It still takes its place in the row total.
2. The score is the row's average, rounded to the nearest integer. Three readings never give an exact half, so no tie rule is needed.

Find the highest score. Return the 0-based indices of every subject that has that score, in ascending order. If the highest score is below 70, return an empty list instead.

## Constraints

- `1 <= len(oxygen) <= 100000`
- `len(oxygen[i]) == 3` for every row `i`
- `-1000 <= oxygen[i][j] <= 1000`
