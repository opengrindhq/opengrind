## Pattern

One pass over a sorted list, writing the gap before each number.

## Key insight

Every missing range starts at the lower bound or just after a number in the list, and ends just before the next number in the list or at the upper bound. So keep the first unsettled number. When the next number in the list is past it, the whole stretch between them is missing.

## Questions that lead there

1. Show `question`. Which numbers are missing, and which of them belong together in one range?
2. How would you find them with no cleverness at all? Show `every-number`, then step through it.
3. The bounds can be two billion apart, and the list holds at most 100 numbers. How many checks is that?
4. Look at the range from 4 to 5. Which numbers in the list tell you where it starts and where it ends?
5. What starts the very first range, when no number in the list comes before it?
6. Suppose everything before 4 is settled and the next number in the list is 6. Can 5 still turn up later?
7. So what can you write at once? Show `walk`, then step through it up to the range from 4 to 5.
8. What happens when the next number is exactly the one you want? Go back to the step at 1.
9. After the last number in the list, what could still be missing? Show the last step.

## Traps

- **Skipping a single missing number.** Ask: "A gap of one number is still missing. How do you write it?" Let them run `single-gap-trap`.
- **Starting at zero.** Ask: "Where does the first range begin? Can it be below zero?" Let them run `lower-bound-trap`.
- **Forgetting the end.** Ask what is still missing after the last number in the list. Let them run `missing-tail`.
- **Returning early on an empty list.** With no numbers in the list, every number between the bounds is missing. Let them run `empty-whole-range`.

## Prerequisites

- Walking a list with one running value.
- Ranges that include both of their ends.
