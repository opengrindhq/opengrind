## Pattern

Counting greater values while the lists grow: swap values for positions, and keep a Fenwick tree for each list.

## Key insight

The values greater than `x` in a list are its length minus the values at or below `x`. A placement changes one list by one value. So that count can be kept in blocks that are quick to read and quick to raise.

## Questions that lead there

1. Show `question`. The second 15 goes in next. How many greater values does each list have, and where does it go?
2. Why isn't the 15 already in `arr1` blue?
3. How would you place every value with no cleverness at all? Show `scan-lists`, then step through it.
4. How many placed values does that look at for 100,000 numbers?
5. You know how long a list is. If you also knew how many of its values are at or below `x`, what would you have?
6. The values go up to a billion. Which of them are ever compared? What could stand in for each one?
7. Show `blocks`. What is each value's position? Then show the blocks. How many positions does block 6 count, and why?
8. Which blocks add up to every value up to 22? Now show the blocks one read adds up.
9. Then 71 joins. Which blocks must go up? Now show them.
10. Show `count-with-blocks`, then step through it. Why are the same blocks read in both trees? Why do only one list's blocks go up?

## Traps

- **Sending every tie to the first list.** Ask what the rule says when the counts tie and one list is longer. Let them run `tie-goes-to-shorter`.
- **Counting equal values as greater.** Ask whether a 15 beats another 15. Let them run `example-4`.
- **Sending a full tie to the second list.** When the counts and the lengths both tie, the value goes to the first list. Let them run `three-ascending`.
- **Using the raw values as positions.** Ask how many blocks a value of a billion would need. Point at `limit-values-mixed`.

## Prerequisites

- Sorting, and removing repeated values from a sorted list.
- Prefix counts: how many items there are up to a point.
- Writing a small number as a sum of powers of two.
