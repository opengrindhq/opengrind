## Pattern

Fix one point as the anchor, name the direction to every other point, and count equal names in a hash map. Then give every point a turn as the anchor.

## Key insight

Points on one line through the anchor lie in one direction from it, or the opposite one. Turn each step to point right, divide it by the greatest common divisor, and every point on the line gets the same key. One pass then counts every line through the anchor.

## Questions that lead there

1. Show `question`. How many points do you need before a line is fixed?
2. So how could you find the best line with no cleverness? Show `every-pair`, then step through it.
3. Which line did that count more than once? What does the whole method cost for 300 points?
4. Now fix one point, the anchor. What do two points have in common when they are on the same line through it? Show `one-anchor` at its start.
5. The step to one point is (4, 2) and to another is (2, 1). Same line or not? How would you write them the same way?
6. What about a point on the other side of the anchor? Step through `one-anchor` as far as the second green point.
7. What does the step look like when the point is straight above? Does anything go wrong?
8. Finish `one-anchor`. It found 3 points. Can we stop here?
9. Which points could be the anchor for the best line? Show `every-anchor`, then step through it.
10. Why must the counts start afresh for each anchor?

## Traps

- **Counting steps without dividing them.** Ask: "Are (1, 2) and (2, 4) the same direction?" Let them run `unreduced-steps`.
- **Using only the first point.** Ask: "Must the best line pass through the first point?" Let them run `best-off-first`.
- **Dividing by a zero step.** Ask what a vertical line does to a slope. Let them run `vertical-trap`.
- **Forgetting to add the anchor.** Ask how many points a count of 2 stands for. Let them run `example-1`.

## Prerequisites

- Hash maps that count keys.
- Integer division and the greatest common divisor, found by Euclid's method.
