## Pattern

Binary search for the first position that passes a test, on a sorted list where the test fails up to some point and passes from there on.

## Key insight

Call value minus position the gap. The values are distinct integers in ascending order, so the gap never falls from left to right. One gap in the middle therefore rules out a whole side. If any position matches, the first one whose gap isn't negative is the smallest match, so only that one needs a last check.

## Questions that lead there

1. Show `question`. Which positions hold their own number here? Which one do we return?
2. How would you find it with no cleverness at all? Show `scan`, then step through it.
3. What did that walk never make use of about the list?
4. Show `gaps` with its values and positions only. One step right, how much does the position grow? How much does the value grow, at least?
5. So what can value minus position do from left to right? Reveal the row of gaps. What gap does a match have?
6. The gap in the middle is negative. What does that say about everything to its left?
7. The middle position matches. Can you stop there? What can you rule out? Show `halve`, then step through it.
8. The search ends on the first gap that isn't negative. Must that gap be 0? Show `no-match`.
9. What if every gap is negative? Where does the search end, and what must you check before you read the list there?

## Traps

- **Stopping at the first match you see.** Ask: "Could a smaller position match too?" Let them run `fixed-run`.
- **Skipping the last check.** Ask: "What does the position you found actually hold?" Let them run `all-ahead`.
- **Reading past the end.** When every value is below its position, the search ends at the list's length. Ask: "Which position did you just read?" Let them run `single-negative`.
- **Setting lo to mid.** With one position left, mid is lo, so the range never shrinks and the loop never ends. Let them run `single-negative`.

## Prerequisites

- Binary search on a sorted list.
- Saying what changes between two neighbouring values.
