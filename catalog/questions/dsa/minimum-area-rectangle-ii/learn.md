## Pattern

Match pairs with a hash map: turn each pair of points into a key, so that two pairs with the same key are a rectangle's two diagonals.

## Key insight

A rectangle's diagonals share their middle and are equally long, and any two pairs of points that agree on both are the diagonals of a rectangle. So look for matching pairs, not for four corners.

## Questions that lead there

1. Show `question`. Which four points look like a rectangle? How would you prove it?
2. How would you find it with no cleverness at all? How many sets of four are there for 50 points?
3. Draw a rectangle and join its opposite corners. What do the two lines have in common?
4. Show `two-diagonals`, the two lines first. The middle is equally far from all four ends. What shape do you get when you join the ends?
5. Now make one of the two lines longer, and keep the middle. What happens to the shape?
6. So which facts would you write down for each pair of points? How do you keep them free of fractions and square roots?
7. How do you find an earlier pair with the same facts, without looking through them all?
8. Show `match-pairs`, then step through it. Before each step, ask whether the new pair has a partner. Stop where only the sums agree.
9. Once two diagonals match, how do you get the area from them?
10. What if three pairs land under one key?

## Traps

- **Only upright rectangles.** Ask: "Does a square turned on its corner count?" Let them run `diamond-square`.
- **Matching only the middle.** Ask: "Must the two diagonals be equally long?" Let them run `same-midpoint`.
- **Overflow in the squared length.** Ask: "How big can a squared length get here?" Let them run `limit-square`.
- **Starting the best area at 0.** Ask: "What does the first rectangle do to that value?" Let them run `axis-square`.

## Prerequisites

- Hash maps with a key made of several numbers.
- Squared distance between two points.
- The cross product of two vectors, and that it measures an area.
