## Pattern

Two passes, one from each end: the largest value so far (prefix maximum) and the smallest value from each position on (suffix minimum).

## Key insight

A cut is safe exactly when no value on its left is bigger than any value on its right. So compare only the largest on the left with the smallest on the right. Equal is fine. One pass from the right works out every smallest value before the walk starts.

## Questions that lead there

1. Show `question`. If you cut somewhere, can sorting a piece move a value across the cut?
2. Show `one-cut` up to the first cut. Which two values end up in the wrong order, and why?
3. Now show the safe cut. There is a 4 on each side. Why is that no problem?
4. So which one value on the left, and which one on the right, decide whether a cut is safe?
5. How would you test every cut with no cleverness? Show `each-cut`, then step through it.
6. Look at the grid in `each-cut`. When the cut moves one place right, how much of the work really changes?
7. The largest on the left is easy to keep as you walk. Why can't you keep the smallest on the right the same way?
8. If you knew the smallest value from position 3 on, how would you get it from position 2 on? Show `from-right`, then step through it.
9. Now show `walk`, and step through it. At position 1 the 2 is small. Why is there still no cut?
10. Why can all the green cuts be made together, and why can no answer have more?

## Traps

- **Asking for strictly smaller.** Ask: "If the largest on the left and the smallest on the right are the same number, does the result come out in order?" Let them run `equal-run`.
- **Counting values already in their final place.** Ask whether every value has to be at home already for a piece to end there. Let them run `swapped-middle`.
- **Comparing the largest so far with the sorted list at the same position.** Ask whether a match there proves that the left side holds the smallest values. Let them run `twin-pairs`.
- **Stopping before the last position.** The end of the list closes a piece too. Ask which piece the last value belongs to. Let them run `one-value`.

## Prerequisites

- Walking a list from either end, and keeping the largest or smallest value so far.
- What sorting a part of a list does, and what it leaves alone.
