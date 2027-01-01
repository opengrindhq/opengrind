## Pattern

Sort by one coordinate so it settles itself, then count by the other with a Fenwick tree. Taking the points in order of x is called a sweep.

## Key insight

Take the points from the largest x down. A rectangle long enough for one point is long enough for every later point, so it joins once and only height is left to check.

## Questions that lead there

1. Show `question`. What must be true of a rectangle's length and height for it to hold a point?
2. What does that say about the rectangle's far corner? Show `corners`, then step through it.
3. How many checks is that for 50,000 rectangles and 50,000 points?
4. A rectangle is long enough for a point at x = 7. Is it long enough for a point at x = 5?
5. So in what order would you take the points? Show `joining`, then step through it.
6. Once only long enough rectangles have joined, which of them don't count?
7. How would you count the joined rectangles lower than y without looking at each one?
8. What if each count covered a few neighbouring heights? Show `blocks`, one part at a time.
9. Which blocks give the count of heights up to 6? Which blocks go up when a rectangle 6 high joins?
10. Put the two together. Show `count-with-blocks`, then step through it.
11. Why does the code read up to `y - 1` and not `y`?

## Traps

- **Leaving out the edges.** Comparing with `<` in place of `<=` misses a point on an edge. Let them run `edge-trap`.
- **Taking away too many.** Reading the count up to `y` also takes away rectangles exactly `y` high. Let them run `same-height`.
- **Handling the points in input order.** A rectangle that joined for a small x is still counted for a larger one. Let them run `mixed-small`.
- **Returning the answers in sorted order.** Each answer belongs at the point's place in the input. Let them run `example-4`.

## Prerequisites

- Sorting a list of positions by a value they point to.
- Writing a number as a sum of powers of two.
- Counting how many items have each value.
