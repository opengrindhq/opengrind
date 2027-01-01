## Pattern

One pass over a string, keeping a single number that compares two sums.

## Key insight

Two totals are equal exactly when their difference is zero. So add the digits at even positions, take away the digits at odd positions, and check for zero at the end.

## Questions that lead there

1. Show `question`. Which digits count toward the even total, and which toward the odd total?
2. The 6 is an even number. Which group does it belong to, and why?
3. How would you work out both totals in the most direct way? Show `split`, then step through it.
4. How much extra room do those two lists take? Is a digit still needed after it has been added?
5. Does the answer depend on what the totals are, or only on how they compare?
6. If you kept just the even total minus the odd total, what would a digit at an even position do to it? And one at an odd position?
7. Show `one-number`, then step through it. What does it mean when the number is below zero?
8. What must the number be after the last digit? Show `ends-ahead`, then step through it.

## Traps

- **Grouping by the digit's value.** Ask: "Is it the digit or its position that has to be even?" Let them run `example-1`.
- **Comparing the two halves of the string.** Ask which positions the first half holds. Let them run `ones-then-zeros`.
- **Comparing each digit with its neighbour.** Equal totals don't need equal pairs. Let them run `zig-zag-ones`.
- **Counting digits instead of adding them.** Two groups of the same size can have different totals. Let them run `example-2`.
- **Using character codes as digits.** In C++ or Java, `'3'` is not the number 3. It only shows when the length is odd. Let them run `example-4`.

## Prerequisites

- Looping over a string with its positions.
- Telling even from odd with the remainder after dividing by 2.
- Turning a digit character into its number.
