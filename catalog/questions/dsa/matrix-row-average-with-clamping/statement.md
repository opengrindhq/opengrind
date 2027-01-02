Each row of `oxygen` holds one subject's three readings, one for each round.

<figure data-figure="question"></figure>

Work out each subject's score like this:

1. A reading outside the range 1 to 100 counts as 0. The total is still divided by three. Readings of exactly 1 and 100 are inside the range.
2. The score is the row's average, rounded to the nearest integer. Three readings never give an exact half, so no tie rule is needed.

Find the highest score. Return the 0-based indices of every subject with that score, in ascending order. If the highest score is below 70, return an empty list.

## Constraints

- `1 <= len(oxygen) <= 100000`
- `len(oxygen[i]) == 3` for every row `i`
- `-1000 <= oxygen[i][j] <= 1000`
