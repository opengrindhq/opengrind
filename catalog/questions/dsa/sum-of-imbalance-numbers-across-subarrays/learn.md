## Pattern

Fix a start, grow the subarray one number at a time, and keep a count that each new number changes by a small, known amount. A table of which values are present takes the place of sorting.

## Key insight

Mark the values that are present on a row of all possible values. The imbalance is the number of holes between blocks of side-by-side values. A new value changes it only through the two boxes beside it.

## Questions that lead there

1. Show `question`. Which of these two neighbouring pairs counts, and why not the other?
2. How would you get the total with no cleverness at all? Show `sort-each`, then step through it.
3. Look at two cells side by side in one row of the grid. How different are their subarrays? How much work do we repeat?
4. Suppose you had a row with a box for each value, and coloured in the ones that are present. Show the start of `grow`. Where would you see the imbalance?
5. A new value arrives and both boxes beside it are empty. What happens to the number of holes?
6. What if one of those boxes is coloured? What if both are? Step through `grow` and check each answer.
7. You know how many different values are present. How many neighbouring pairs do they make? Which of those pairs have no hole?
8. Why must we look at both boxes, not only the one above? Show `one-side`, then step through it.
9. What should happen when a value arrives that is already there? Show `repeat`, then step through it.

## Traps

- **Looking at one side only.** Ask: "If 1 is here and 2 arrives, which box tells you that they touch?" Let them run `step-up-pair`.
- **Counting a repeat as a new value.** Ask what a second 1 does to the sorted order. Let them run `example-3`.
- **Keeping the old values when the start moves on.** Ask which numbers the new subarray holds. Let them run `example-4`.
- **Counting jumps of exactly 1.** Ask what the question says about 1 and 2. Let them run `step-up-pair`.
- **Comparing neighbours without sorting.** Ask whether being side by side in the list is the same as being side by side in sorted order. Let them run `example-1`.

## Prerequisites

- Nested loops over the starts and ends of subarrays.
- An array of true and false values, indexed by a number.
- What sorting does to equal values: it puts them side by side.
