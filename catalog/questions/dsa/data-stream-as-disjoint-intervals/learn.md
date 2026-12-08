## Pattern

A stream of changes to a set of ranges, where each change touches only the ranges next to it.

## Key insight

A new number can only change the ranges right beside it: the one before it, the one after it, or neither. If the ranges stay in order, those neighbours are found by a search, and nothing else needs to be touched.

## Questions that lead there

1. When a new number arrives, which ranges could it change?
2. What is the shape of a range? What must be true of the two ranges either side of a new number?
3. If a number is already covered, what should happen to the ranges?
4. How would you find the range that is just before a new number, without looking at every range?
5. Can one new number ever join two ranges at once? What then?

## Traps

- **Joining one side only.** Ask: "If 1 and 3 are in the list, what does a 2 do to each of them?" Let them run `join-both-sides-trap`.
- **Repeats.** Ask: "Does a number that is already covered make a new range?" Let them run `duplicates-only`.

## Prerequisites

- Sorted lists and binary search.
- Ranges of integers, and how they touch and overlap.
