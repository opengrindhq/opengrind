## Pattern

Count odd or even with a set: whatever comes up an even number of times cancels, and what stays tells you if the whole is right.

## Key insight

In an exact fill, corners meet in twos or fours everywhere except at the box's own four corners. So toggle every corner in a set. Only those four may stay, and the areas must add up to the box.

## Questions that lead there

1. Show `question`. In what two ways can a fill go wrong?
2. What must the areas add up to? Is that test enough? Show `same-area`, then step through it.
3. How would you make sure no two pieces overlap? Show `every-pair`, then step through a few pairs.
4. How many pairs is that for 20,000 pieces?
5. Now look at the points where corners meet. Show `corners-meet` at the points inside. How many pieces have a corner at each?
6. Can that number ever be 1 or 3 inside the box? How much of a turn does a corner fill, and a straight edge?
7. Which points have exactly one? Show the last group of `corners-meet`.
8. We only care about odd or even. How can a set keep track of that? Show `toggle`, then step through it.
9. What does the set say about a piece that is given twice? Show `twice`, then step through it.
10. So why do the two checks together leave no room for a gap or an overlap?

## Traps

- **Checking only the area.** Ask: "Can an overlap make up for a gap?" Let them run `overlap-equal-area`.
- **Checking only the corners.** Ask what a piece laid on top of itself leaves in the set. Let them run `square-under-square`.
- **Counting touching pieces as an overlap.** In the pair check, comparing with "at most" in place of "less than" does this. Let them run `two-halves`.
- **Checking only how many points are left.** Four points can be left that are not the box's corners. Ask which four they should be, and let them run `four-left-trap`.

## Prerequisites

- The area of a rectangle, and the smallest box around several rectangles.
- A set, and adding or removing a point in constant time.
