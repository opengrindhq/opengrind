## Pattern

Count what can stay instead of what moves, then find it with one greedy scan that matches a prefix in order.

## Key insight

Only the last element can be taken, so moving one element moves everything after it. What stays is a prefix of `current`, and it must appear in the same order in `desired`.

## Questions that lead there

1. Show `question`. Which element can the first operation take, and where can it go?
2. Show `cuts` with only the pair out of order. Can both of these elements stay where they are? Why not?
3. What must come off before the earlier one can move? And before the later one? Step through `cuts`.
4. So if one element never moves, what do you know about everything in front of it?
5. The other elements must each move at least once. Is once enough? Show `moves`, then step through it.
6. Why does each element go in front of the ones still waiting at the end?
7. How do you find the longest front stretch that is in order in `desired`? Show `scan`, then step through it.
8. When a value appears twice in `desired`, which copy should you match? What does a later one leave you?
9. What does the scan say when `desired` holds a value `current` doesn't? Show `missing`, then step through it.

## Traps

- **Keeping elements from anywhere.** The longest run in the same order in both arrays may not start at the front. Ask: "What must come off before the 1 can move?" Let them run `rotated-five`.
- **Skipping the check that the values are the same.** Ask what an operation can do to a value. Let them run `missing-value`.
- **Comparing the values as sets.** Ask how many times each value must appear. Let them run `counts-differ`.
- **Matching from the back.** Ask which end of the array never has to move. Let them run `rising-shift`.
- **Stopping at the first difference.** Kept elements can have moved ones between them. Ask whether 1 can stay when the wanted array starts with another number. Let them run `example-1`.

## Prerequisites

- Arrays and a single pass over them.
- Sorting, or counting values with a hash map.
- What a subsequence is: some elements of a list, in their order.
