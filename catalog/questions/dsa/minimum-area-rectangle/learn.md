## Pattern

Choose two items that fix the answer, then look the rest up in a hash set.

## Key insight

Two opposite corners fix the whole rectangle. The other two corners have only one place each, so two lookups replace a search for the third and fourth point.

## Questions that lead there

1. Show `question`. Which four points make the rectangle? How can you tell from their coordinates alone?
2. How would you find it with no cleverness at all? Show `every-four`, then step through it. What do the red values mean?
3. How many groups of four are there for 500 points?
4. Suppose I give you just two corners. Which two would tell you where the whole rectangle is?
5. Take (0, 0) and (3, 5) as those two. Where must the other two corners be?
6. How do you find out whether a point is there, without reading the whole list?
7. Can two points with the same x be opposite corners? What would the lookups say about them?
8. Show `opposite-corners`, then step through it. Before each step, ask where the other two corners would be.
9. Why does the same rectangle turn up twice? Does it matter?
10. What if the code looked up only one of the other two corners? Show `one-corner`, then step through it.

## Traps

- **Checking only one of the other corners.** Ask: "What if the fourth corner is empty?" Let them run `corner-trap`.
- **Letting pairs that line up through.** Ask: "Where are the other two corners when both points have the same x?" Let them run `shared-lines`.
- **Returning a huge starting value.** Ask: "What comes back when there is no rectangle?" Let them run `no-answer-trap`.

## Prerequisites

- Hash sets: asking whether an item is present.
- The area of a rectangle from the coordinates of its corners.
- Going through every pair with two loops.
