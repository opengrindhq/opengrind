## Pattern

For every position, find the nearest marked position. Sweep the array once from each side, carrying the most recent marker you have seen.

## Key insight

The nearest marker to a position is either on its left or on its right. A sweep from the left sees every marker on the left, a sweep from the right sees every marker on the right. Taking the smaller of the two distances gives the answer with two linear passes instead of a check against every marker.

## Questions that lead there

1. For one index, how do you find the nearest copy of `c` by hand? Which copies do you look at?
2. If there are many copies, how many checks does that cost for every index together?
3. Walk the string from the left. At each index, which copy would you need to remember?
4. Does a copy on the right ever matter for an index on the left? Try `baab` by hand.
5. How could you get the copies on the right without a second scan of every index?

## Traps

- **Measuring only to the copy on the left.** `b-between` fails if the pass ignores copies on the right.
- **Measuring only to the first copy.** `repeat-b-trap` shows a later copy can be the nearest.
- **Leaving the start unset.** `lone-f-at-end` has no copy on the left of its first indices, so they need the right pass.

## Prerequisites

- Strings and reading them by index.
- Absolute difference between two positions.
- Writing a loop that runs forwards and backwards.
