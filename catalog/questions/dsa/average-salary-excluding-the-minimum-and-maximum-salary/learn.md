## Pattern

Read a list once and keep a few running numbers, then combine them at the end.

## Key insight

The average depends on the total and on the two extremes, not on the order of the salaries. Knowing the total, the lowest and the highest is enough to find the sum of everyone in the middle. The count of salaries left is always the list's length minus two.

## Questions that lead there

1. Which salaries does the average leave out? Do their positions in the list matter?
2. If you could only look at the list once, what would you need to remember as you go?
3. How many salaries are in the average for a list of seven?
4. Once you know the total and the two extremes, how do you get the sum of the rest?
5. What happens to your answer if the total doesn't divide evenly by the count?

## Traps

- **Dropping the first and last.** Ask where the lowest and highest salaries sit in the list. Let them run `unsorted-ends`.
- **Whole-number division.** Ask what the answer should look like when the sum leaves a remainder. Let them run `remainder-trap`.
- **Looking at all but the last salary.** Ask what happens when the last salary is the smallest. Let them run `last-is-lowest`.

## Prerequisites

- Loops over a list, and keeping a running total.
- The difference between whole-number and decimal division.
