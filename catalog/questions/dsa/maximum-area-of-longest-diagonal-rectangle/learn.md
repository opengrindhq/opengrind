## Pattern

One pass over a list, keeping the best item so far, with a second rule for ties.

## Key insight

The sum length × length + width × width is the area of a square whose side is the diagonal. So a larger sum means a longer diagonal, and equal sums mean equal diagonals. The sums are integers and need no square root. When two sums are equal, the area decides.

## Questions that lead there

1. Show `question`. Which rectangle has the longest diagonal? Which has the largest area? Are they the same one?
2. How do you work out a diagonal from the two sides?
3. Do you need its exact length, or only which of two is longer?
4. Show `longer`, then step through it. One square fits inside the other. What does that say about their sides?
5. A rectangle has lost to another. Can it still be the answer? So how many must you remember?
6. What do you keep about the best rectangle so far? Why is its sum alone not enough?
7. Show `keep-longest`, then step through it. Before the second step, ask whether [6, 6] will replace [2, 9].
8. Show `tie`, then step through it. Two sums are equal. What does the statement say to compare now?
9. Show `tie-ignored`. This version tests only for a larger sum. What does it return, and why is that wrong?

## Traps

- **Returning the largest area.** Ask: "Must the rectangle with the largest area have the longest diagonal?" Let them run `biggest-area-loses`.
- **Keeping the first of a tie.** Ask: "Two diagonals are equal. Which rectangle does the statement want?" Let them run `tie-then-area`.
- **Replacing on every tie.** Ask: "What if the rectangle with the larger area came first?" Replacing the best on any equal sum loses it. Let them run `tie-larger-first`.

## Prerequisites

- One pass over a list that keeps a best value.
- The Pythagorean theorem: how the two sides give the diagonal.
