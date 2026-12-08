## Pattern

Choose whole groups by size. Each value is a group, and taking a value removes the whole group at once.

## Key insight

Removing a value clears all of its copies, so the value with the most copies clears the most room. Taking the biggest groups first reaches half the array with the fewest values, and no other order can do better.

## Questions that lead there

1. If you remove one value, how many entries leave the array?
2. Which value would you remove first if you could remove only one? Why that one?
3. After that choice, does the next choice change?
4. If the removed copies are already at least half, what is left to do?
5. How would you find the biggest groups quickly?
6. Is exactly half allowed to remain, or must the remainder be smaller?

## Traps

- **Taking values in order of first appearance.** Ask which value clears more entries. Let them run `first-seen-trap`.
- **Stopping only below half.** Ask whether exactly half is allowed to remain. Let them run `pair-tie`.

## Prerequisites

- Counting occurrences with a table.
- Sorting, or bucketing values by count.
- An exchange argument, at least informally: why swapping a smaller group for a bigger one never hurts.
