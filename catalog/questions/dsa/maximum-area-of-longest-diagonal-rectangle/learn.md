## Pattern

Keep the best item seen so far under a rule with two parts, where the second part settles ties.

## Key insight

The diagonal grows with the sum of the squares of the two sides, so that sum can be compared exactly, without a square root. When two sums tie, the area decides.

## Questions that lead there

1. What is the diagonal of a rectangle, in terms of its sides?
2. If you compare two diagonals, do you need the square root to get the same answer?
3. What should happen when two rectangles have the same diagonal?
4. Does the biggest rectangle always have the longest diagonal?
5. What do you need to remember from the rectangles you have already seen?

## Traps

- **Using the biggest area.** Ask whether a large rectangle must have a long diagonal. Let them run `biggest-area-loses`.
- **Ignoring the tie rule.** Ask what the statement says when two diagonals are equal. Let them run `tie-then-area`.

## Prerequisites

- A single pass that keeps a best value.
- The Pythagorean relation between the sides and the diagonal.
