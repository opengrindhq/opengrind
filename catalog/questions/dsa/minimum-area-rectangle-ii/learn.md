## Pattern

Geometry with a search over pairs: find four points that form a rectangle by matching their diagonals.

## Key insight

The two diagonals of a rectangle cross at the same middle point and have the same length. So two different pairs of points that share a middle point and a squared length are the diagonals of one rectangle. Group every pair by those two values, and each group that holds two pairs gives a rectangle you can measure.

## Questions that lead there

1. Pick any four of the points. How many sets of four are there for 50 points? Is checking each set practical?
2. Take a rectangle and list its corners in order. Which two corners sit opposite each other? What pairs of points are those?
3. Look at the two diagonals of a rectangle. Where do they cross, and how long is each one?
4. If two pairs of points cross at the same spot and have the same length, what shape do their four endpoints make?
5. How could you find matching pairs without comparing every two pairs with each other?
6. Once two diagonals match, how could you get the area from them?

## Traps

- **Only axis-aligned sides.** The student searches only for corners that line up with the axes. Ask: "Does a square turned on its corner count?" Let them run `diamond-square`.
- **Matching only the middle.** The student groups pairs by their middle point alone. Ask: "Must the two diagonals be equally long?" Let them run `same-midpoint`.
- **Overflow in the lengths.** Squared distances at coordinates near 40000 pass the 32-bit range. Ask: "What is the largest squared distance here?" Let them run `limit-square`.
- **Best kept from zero.** The student starts the best value at 0 and keeps the smaller one, so it never rises. Ask: "What does the first rectangle you find do to that value?" Let them run `axis-square`.

## Prerequisites

- Dictionaries with tuple keys.
- The cross product of two vectors, and how it gives an area.
- The facts that a rectangle's diagonals are equal and bisect each other.
