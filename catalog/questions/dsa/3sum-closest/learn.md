## Pattern

Sort the list, fix one value, and scan the rest from both ends so that each step rules out a block of choices.

## Key insight

In sorted order, the sum of a fixed value and two others moves in a known direction when one of the others moves. So a pointer that gives a sum that is too small can move up without losing any closer candidate.

## Questions that lead there

1. How many triples are there for 500 values?
2. If the values are sorted, what happens to the sum when the left pointer moves up?
3. Which candidates does a move of the right pointer rule out?
4. When the two pointers meet, what has been checked, and what is left?
5. Where does the closest sum get recorded, and what must it be compared against?

## Traps

- **Missing the last first value.** Ask: "Does your loop try the third-last value as a first value?" Let them run `last-start-trap`.
- **Missing the final adjacent pair.** Ask: "When the pointers are next to each other, has that pair been measured?" Let them run `last-pair-trap`.
- **Comparing signed differences.** Ask what happens when the target is far above every sum, and far below every sum. Let them run `target-above-all` and `negatives`.

## Prerequisites

- Sorting a list.
- Two pointers moving inward.
- Absolute value as a distance.
