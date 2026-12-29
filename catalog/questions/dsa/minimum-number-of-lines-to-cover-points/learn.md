## Pattern

Bitmask dynamic programming: keep the fewest lines for each set of covered points, and always cover the first missing point next.

## Key insight

Some line has to cover the first point still missing, and the order of drawing lines doesn't matter. So the next line can always be one through that point.

## Questions that lead there

1. Show `question`. Can one line cover all four points? Which lines pass through more than one of them?
2. How would you find the fewest lines with no cleverness at all? Show `every-group`, then step through it.
3. Why can it stop at the first group that works? How many lines can ten points make, and how many groups of five?
4. What if you always took the line with the most points left? Show `fullest-first`, then step through it.
5. Look at one point that nothing covers yet. What do you know about the final answer and that point?
6. Does it matter in which order you draw the lines? So which point can you deal with first?
7. Two different choices have covered the same points. Which one is worth keeping?
8. Show `covered-sets`, then step to the first count for all four points. Which later step beats it, and from which set?
9. How would you write a set of points as one number? How do you add a line's points to it?
10. Why is each count final by the time you extend that set?

## Traps

- **Counting only the two points that made the line.** Ask: "What else does that line pass through?" Let them run `diagonal-trap`.
- **Taking the fullest line first.** Ask: "Does the line with the most points always belong to the best answer?" Let them run `example-4`.
- **No line for a point on its own.** Ask what happens when there is no second point to draw through. Let them run `single-point`.
- **Drawing a line from a point to itself.** Ask what the direction check says when both steps start and end at one point. Let them run `example-1`.
- **Comparing slopes with division.** Ask for the slope of a vertical line. Let them run `example-2`.

## Prerequisites

- Subsets and bits: a small set as one number, and bitwise OR to join two sets.
- Dynamic programming, where each state keeps its best answer so far.
- Checking whether three points are on one line.
