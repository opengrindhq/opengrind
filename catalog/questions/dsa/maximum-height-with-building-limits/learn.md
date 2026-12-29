## Pattern

Sort the limits, lower each one with a pass from either side, then solve each gap between two neighbors with a formula.

## Key insight

A limit holds down the whole row: it allows any building the limit plus the distance. Two passes over the sorted limits are enough to make each one true. Then the highest point in a gap is where the two slopes meet: half of the two caps plus the gap, rounded down.

## Questions that lead there

1. Show `question`. Building 6 must be 0. How tall can building 5 be? And building 4?
2. So what does one limit allow a building some steps away?
3. Several limits each allow a building something. Which one does it follow? Show `every-building`, then step through it.
4. Why do the smallest amounts always make a valid row?
5. A row can have a billion buildings but only 100,000 limits. Which buildings could we skip?
6. In that picture, building 7 has limit 6. Could it ever be 6 tall? Show `from-left`, then step through it.
7. After that walk, building 7 may be 5 and building 9 only 1. What is wrong? Show `from-right`, then step through it.
8. Take two neighboring caps. Walk one step to the right: what happens to the slope from the left, and to the one from the right? What does that say about their sum?
9. So how high can the row get in that gap? Show `gaps`, then step through it.
10. What about the buildings after the last limit?
11. What if we skipped the walk back? Show `left-only`, then step through it.

## Traps

- **Walking only from the left.** Ask: "Building 6 must be 0. How tall can building 5 be?" Let them run `forward-trap`.
- **Forgetting the stretch after the last cap.** Ask what happens with no limits at all. Let them run `example-2`.
- **Taking the tallest cap as the answer.** The best building often stands between two caps. Let them run `example-3`.
- **Leaving building 1 out of the limits.** Ask where the first gap starts. Let them run `single-tall-cap`.
- **Not sorting the limits.** They can come in any order. Let them run `unsorted-caps`.
- **Rounding the half up.** Heights are whole, and the lower slope is at most half the sum. Let them run `example-1`.

## Prerequisites

- Arrays, and walking them from either end.
- Sorting a list of pairs by the first number.
