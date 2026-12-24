## Pattern

One pass with a running maximum (prefix maximum), compared with the position at each step.

## Key insight

The values are exactly 0 to n - 1, each used once. So the values up to position i are 0 to i exactly when the largest of them is i. A cut there is safe. When the largest is above i, that value belongs further right, and a cut would lock it on the left.

## Questions that lead there

1. Show `question`. If you cut somewhere, can sorting a piece move a value across the cut?
2. How would you find the most pieces with no cleverness? Show `every-cut`, then step through it.
3. Look at the crossed rows in `every-cut`. Which cut do they all share?
4. So can you judge one place for a cut without knowing the other cuts? Show `one-cut` up to the early cut. What went wrong?
5. Now show the safe cut. What must the left part hold for a cut after position 2? And after position i?
6. The left part has i + 1 different values, none below 0. What is the smallest its largest value can be? What if the largest is exactly that?
7. Show `walk`, then step through it. At position 1, the value 1 is in its own place. Why is there no cut?
8. At position 2, which one number tells you that no value is missing?
9. Why can all the green cuts be made together, and why is no better answer possible?

## Traps

- **Counting values already in their own place.** Ask: "The 3 is the only one at home. Is that the only place a piece can end?" Let them run `fixed-point-trap`.
- **Comparing before taking the new value.** The largest value must include the one at this position. Ask what the code compares at position 0. Let them run `sorted-ten`.
- **Stopping before the last position.** The end of the list closes a piece too. Ask: "Which piece does the last value belong to?" Let them run `zero-first`.

## Prerequisites

- Walking a list with an index, and keeping the largest value so far.
- What sorting a part of a list does, and what it leaves alone.
