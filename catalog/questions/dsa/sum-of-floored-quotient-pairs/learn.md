## Pattern

Count how often each value appears, then walk each divisor's multiples and add up how many numbers reach them.

## Key insight

The quotient of `x` by `d` is how many multiples of `d` are at most `x`. So all the quotients by `d` add up to one count for each multiple: how many numbers are at least that multiple.

## Questions that lead there

1. Show `question`. Does the pair of a number with itself count? What about two equal numbers at different places?
2. How would you get the answer with no cleverness? Show `every-pair`, then step through it.
3. How many divisions is that for 100,000 numbers?
4. Keep the divisor at 2. Without dividing, how could you see that 2 fits in 5 twice? Show `two-ways` up to the row counts.
5. What does one green dot stand for?
6. Count the same dots down each column. What does the column of 4 tell you about the numbers? Show the last stage.
7. We need that column count for any value. If you know how many numbers reach 5, how do you get how many reach 4? Show `reach`, then step through it.
8. Which columns does divisor 5 need? And divisor 2, which is in the list twice? Show `multiples`, then step through it.
9. How many multiples does a small divisor have, and a large one? If every value up to 100,000 appears, is the whole walk too long?

## Traps

- **Using each value once.** A repeated number makes its own pairs, both as the number divided and as the divisor. Let them run `repeat-trap`.
- **Forgetting the copies of the divisor.** The counts already hold every copy of the number being divided. Ask: "Who multiplies for the second 3 as a divisor?" Let them run `repeat-trap`.
- **Counting numbers above a multiple, not at least it.** A number equal to the multiple still holds that last whole divisor. Let them run `lone-one`.
- **Stopping before the largest number.** The largest number can itself be a multiple. Let them run `three-twos`.
- **A 32-bit total.** Equal numbers alone can pass it. Let them run `large-all-max`.

## Prerequisites

- Counting values in an array indexed by value.
- Running totals over an array.
- Whole-number division and remainders.
