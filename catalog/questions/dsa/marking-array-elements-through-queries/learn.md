## Pattern

Sort once, then walk: line up the positions from smallest value to largest, and let every query continue the same walk.

## Key insight

Values never change and a mark never comes off. So everything the walk has passed is marked, and the next unmarked position it meets is the smallest one left.

## Questions that lead there

1. Show `question`. Which elements does the first query mark, and what is left?
2. When one element gets marked, what happens to the sum of the unmarked ones? Do you ever need to add them all up again?
3. How would you find the k smallest by doing just what the query says? Show `every-search`, then step through it. How many positions does each pick look at?
4. What stays the same from one query to the next? Can a value change, or a mark come off?
5. If the values stood in line from smallest to largest, what would a query do with each one it met?
6. Where should the next query start: at the front of the line, or where the last one stopped? Show `one-walk`, then step through it. What colour is never behind the arrow?
7. What if the arrow meets a marked value? Does it count as one of the k? Show `wasted-pick`, then step through it.
8. When does a query stop before it has made k marks?
9. How far can the arrow move over all the queries together?

## Traps

- **Letting a marked element use up a pick.** Ask: "Did that step mark anything new?" Let them run `marked-picks-trap`.
- **Taking the query's own element off twice.** Ask: "What if index is already marked?" Let them run `repeated-index`.
- **Putting the later position first on a tie.** Ask: "Which of two equal values does the rule mark first?" Let them run `ties-across-queries`.
- **Walking past the end.** Ask: "What if k is larger than what is left?" Let them run `more-marks-than-left`.
- **A sum that is too large for 32 bits.** Ask: "How large can the first sum be?" In C++ or Java, let them run `large-all-max`.

## Prerequisites

- Sorting positions by the values they hold.
- Keeping one true-or-false mark for each position.
- Keeping a running total instead of adding everything up again.
