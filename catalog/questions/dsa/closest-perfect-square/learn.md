## Pattern

Find where a number falls among the perfect squares, then compare only its two neighbours.

## Key insight

Only the squares on either side of the number can be the closest. Any other square lies beyond one of those two, so it is farther away. The square root, rounded down, gives both neighbours at once.

## Questions that lead there

1. Show `question`. Which perfect square is closest to 21, and how far away is it?
2. How would you find it by trying squares one after another?
3. When can you stop trying? Show `every-square`, then step through the first row.
4. In the row for 16, why does the walk stop at 16?
5. How many squares would that try for a number near a billion?
6. Show `neighbours` up to the two neighbours. Could 9 be closer to 21 than 16 is? Could 36 be closer than 25?
7. So how many distances do you need? Show the rest of `neighbours`.
8. How can you jump straight to the square just below a number? Show `two-distances`, then step through it.
9. Could the two distances ever be equal? Ask how far apart 16 and 25 are, and whether that splits into two equal whole parts.

## Traps

- **Reporting the square below every time.** Ask which squares sit on each side of 24, and how far each one is. Let them run `round-up-trap`.
- **Always taking the square above.** Ask how far 5 is from 4 and from 9. Let them run `example-3`.
- **Returning a negative distance.** Subtracting the square from the number gives a negative value when the square is larger. Ask what they return for 21, and let them run `example-1`.

## Prerequisites

- What a perfect square and a square root are.
- A loop over a list that builds a list of answers.
