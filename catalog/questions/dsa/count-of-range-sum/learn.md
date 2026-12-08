## Pattern

Divide and conquer over the running totals: count the pairs that cross the middle, and sort each half on the way up so those counts are fast.

## Key insight

Every stretch is the difference of two running totals. For a fixed later total, the earlier totals that make a stretch in range fall in one window. Once the earlier totals are sorted, each window is found with two binary searches.

## Questions that lead there

1. How many stretches are there in a list of 100,000 numbers? How many pairs of running totals is that?
2. What is the total of a stretch in terms of two running totals?
3. For a later total, which earlier totals give a stretch in range?
4. If the earlier totals were sorted, how would you count one window quickly?
5. Which pairs are left over once you have counted the pairs that cross the middle?
6. What do you already have, after sorting each half, that helps the level above?

## Traps

- **Treating the upper bound as exclusive.** Ask: "What happens to a stretch whose total equals upper?" Let them run `upper-bound-hit`.
- **Assuming the running totals only climb.** Ask what a negative number does to a running total. Let them run `zeros-and-cancel`.
- **Missing the pairs inside one half.** Ask whether a stretch can sit entirely in the left half. Let them run `repeats-in-range`.

## Prerequisites

- Running totals and prefix sums.
- Binary search on a sorted list, and counting values in a range.
- Merge sort, including what it does on the way back up.
