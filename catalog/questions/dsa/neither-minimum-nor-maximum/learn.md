## Pattern

Find two boundary values in one pass, then pick any item that lies strictly between them.

## Key insight

A number is neither extreme exactly when it is strictly between the smallest and the largest values. Positions in the list do not decide it.

## Questions that lead there

1. What two values decide whether a number is an extreme?
2. How would you find those two values?
3. Once you know them, how do you test one number?
4. What happens when the list holds only two numbers?
5. Does the position of a number in the list tell you anything about its value?

## Traps

- **Looking at the ends of the list.** Ask whether the smallest value has to be at the first or last position. Let them run `min-inside-trap`.
- **Returning the middle after sorting.** Ask what the middle is for a list of two numbers. Let them run `pair-trap`.

## Prerequisites

- Arrays and a single pass over them.
- Finding the minimum and maximum of a list.
