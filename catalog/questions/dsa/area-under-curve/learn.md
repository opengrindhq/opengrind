## Pattern

One pass over neighbouring pairs, adding up what each pair contributes.

## Key insight

The area under a flat edge is one rectangle, as wide as the edge and as high as its `y`. A vertical edge has a width of 0, so the same sum gives 0 for it.

## Questions that lead there

1. Show `question`. Which pieces is this curve made of?
2. Cut the ground into strips one unit wide. What is the area of one strip? Show `strips`, then step through it.
3. When does a strip's height differ from the one before it?
4. How many strips are there if the curve has 4 points but is a million wide?
5. Show `one-rectangle` at the strips. What do all the strips under this edge have in common? Now show the rectangle.
6. Which two numbers give that rectangle's area, and where are they in `xs` and `ys`?
7. What does the same sum give for a vertical edge? Show `sweep`, then step through it.
8. Could any ground be counted twice, or missed?
9. What if the loop moved two points at a time? Show `every-other`, then step through it.

## Traps

- **Skipping every other edge.** Ask: "Must a vertical edge come after a flat one?" Let them run `all-equal`.
- **Adding a vertical edge's length.** Ask how much ground lies under it. Let them run `example-3`, where the answer is 0.
- **Width times the tallest height.** That counts ground above the lower edges too. Let them run `example-1`.
- **A 32-bit total.** Ask for the largest possible answer. Let them run `wide-gaps`.

## Prerequisites

- Arrays and a single pass over them.
- The area of a rectangle.
- How large a number a 32-bit integer can hold.
