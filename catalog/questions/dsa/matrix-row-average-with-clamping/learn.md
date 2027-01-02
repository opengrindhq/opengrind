## Pattern

One pass over the rows, keeping the best score so far and every row that ties with it.

## Key insight

A row that scores less than one already seen can never be in the answer. So only the best score and the rows that have it need to be remembered.

## Questions that lead there

1. Show `question`. Row 0 has a reading of 120. What does it count as, and what do we divide the total by?
2. Three readings are added and divided by 3. What can be left over, and which way does each case round?
3. Show `score-rows`, then step through it. Why does row 4 score 95 when its total is 284?
4. Now every row has a score. How would you find all the rows with the highest one? Show `pick-rows`, then step through it.
5. Once one row has scored 95, do we still need the row that scored 75?
6. So what two things are enough to remember while going down the rows?
7. A new score can be higher, equal or lower. What happens to the list in each case? Show `one-pass`, then step through it.
8. When is it safe to compare the best score with 70?

## Traps

- **Dropping the fraction.** Ask what 209 divided by 3 rounds to. Let them run `rounding-trap`.
- **Leaving a bad reading out of the average.** Ask how many rounds there were. Let them run `clamped-not-dropped`.
- **Comparing totals or raw averages.** Ask whether 285 and 284 can give the same score. Let them run `example-4`.
- **Keeping only the first best row.** Let them run `ties-many`.
- **Not emptying the list when a row beats the best.** Let them run `increasing-rows`.

## Prerequisites

- Looping over the rows of a grid.
- Integer division and remainder.
