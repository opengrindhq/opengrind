## Pattern

Test each possible cut once, using what is known about the values on both sides, and count the cuts that are safe.

## Key insight

A cut is safe when every value on the left is no bigger than every value on the right. Then sorting the pieces keeps the order. So you only need the largest value on the left and the smallest value on the right, and both can be computed in one pass each.

## Questions that lead there

1. What does the joined result look like at a cut where a big value sits on the left?
2. Do the two sides need to be sorted, or only to fit together?
3. For one cut, which values on each side decide whether it is safe?
4. How could you get the smallest value to the right of each position without looking at all of them every time?
5. Does the last position always make a valid cut? Why?

## Traps

- **Requiring a strict gap.** Equal values can sit on both sides of a cut. Ask: "What if the left largest and the right smallest are the same number?" Let them run `equal-run`.
- **Counting positions where a value sits in its sorted place.** Ask whether a value in the middle of the list has to be in its final place for a cut to work. Let them run `swapped-middle`.
- **Matching the largest so far to the sorted value at the same index.** Ask whether the left side really holds the smallest values. Let them run `twin-pairs`.

## Prerequisites

- Single passes over a list and building a helper list from the right.
- Comparing the largest of a prefix with the smallest of a suffix.
