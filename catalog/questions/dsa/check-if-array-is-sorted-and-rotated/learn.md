## Pattern

Compare each value with its neighbour around a circle, and count where the order breaks.

## Key insight

Going around the circle, a sorted list drops once, at the wrap from the last value to the first (never, if all values are equal). A shifted sorted list is two sorted runs joined end to end, so it drops at most once too. Equal neighbours are not drops, and the pair that wraps from the last value to the first must be checked too.

## Questions that lead there

1. What does a sorted list look like when you read it pair by pair?
2. Where does the shift put the join? Is that join a drop?
3. How many drops can two sorted runs joined together have?
4. What changes if you forget the pair from the last value back to the first?
5. Can you answer without trying every shift?

## Traps

- **Forgetting the wrap pair.** A shifted list usually drops at the join inside the list, and the wrap pair is then the one that rises. A check that skips the wrap pair needs a rule for the join, and "no drops" rejects it. Let them run `no-wrap-trap`.
- **Allowing one drop without the wrap.** Ask whether a list can drop twice when the wrap is counted. Let them run `two-drops-trap`.

## Prerequisites

- Comparing neighbours in a list.
- Reading an array as a circle, with indexes wrapping around.
