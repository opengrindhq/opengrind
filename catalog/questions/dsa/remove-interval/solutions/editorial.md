## Trim each interval

Walk through the intervals once, from left to right. The removed range is one fixed pair of numbers, so each interval is checked against it on its own.

An interval can keep a piece on its left, a piece on its right, both, or neither. It keeps a left piece when it starts before the removed range begins, and that piece ends where the removed range begins or at its own end, whichever comes first. It keeps a right piece when it ends after the removed range finishes, and that piece starts where the removed range finishes or at its own start, whichever comes later. An interval that touches the removed range only at a point keeps its whole length, since no piece of positive length is cut away. An interval that sits entirely inside the removed range keeps nothing.

The pieces come out in the same order as the intervals, and they never overlap, so no sorting is needed. Time is O(n) for n intervals, and space is O(n) for the result.

## Walkthrough

Take intervals 1 to 5, 7 to 9 and 12 to 20, removing 3 to 8. The first interval starts before 3, so it keeps 1 to 3. It ends at 5, which is not after 8, so it keeps no right piece. The second starts at 7, which is not before 3, and ends at 9, which is after 8, so it keeps 8 to 9. The third is past the removed range on both counts, so it keeps 12 to 20 whole. The answer is 1 to 3, 8 to 9 and 12 to 20.
