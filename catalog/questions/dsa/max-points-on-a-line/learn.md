## Pattern

For each point, group the others by the direction from it. Points that share a direction from one anchor lie on one line through that anchor.

## Key insight

Each line through an anchor has a single direction, and every point on it gives the same direction. A direction can be written in one common form by dividing out the greatest common divisor, so a hash map counts a whole line at once. Trying every anchor gives every line.

## Questions that lead there

1. Take two points. Which other points could lie on the line through them, and how would you check one?
2. Pick a point as the anchor. Which points share a line with it, and what do those points have in common?
3. Take the points (0, 0), (1, 2) and (2, 4) from the origin. Are their steps the same? How could you make them look the same?
4. What happens to a vertical step, where dx is zero?
5. Does every best line pass through the first point? How would you find the best line that does not?

## Traps

- **Counting directions without reducing them.** Ask: "Are (1, 2) and (2, 4) the same direction?" Let them run `unreduced-steps`.
- **Using only the first point.** Ask: "Must the best line pass through the first point?" Let them run `best-off-first`.
- **Dividing by a zero step.** Ask what a vertical line does to a slope. Let them run `vertical-trap`.

## Prerequisites

- Hash maps that count keys.
- Integer division and the greatest common divisor, found by Euclid's method.
