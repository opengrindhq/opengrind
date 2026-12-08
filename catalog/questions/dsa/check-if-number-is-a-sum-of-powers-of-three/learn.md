## Pattern

Write the number in another base and read its digits.

## Key insight

Each power of three can be used at most once, so each digit of n in base three must be 0 or 1. A digit of 2 would need its power twice, so the answer is false. Otherwise the digits name exactly the powers to add.

## Questions that lead there

1. Can the same power appear twice in the sum? What would that do to the total?
2. Which powers of three add up to 6? Is there a set that works?
3. Which numbers can you make from the powers up to 3 to the power 2? What do they have in common?
4. When you repeatedly divide by 3, what does each remainder tell you?
5. Which remainder would show that a power is needed twice?

## Traps

- **Checking only the last digit.** Ask: "Is the first remainder enough, or does a later one matter too?" Let them run `six-trap`.
- **Allowing a power twice.** Ask: "Can the number 2 be a sum of distinct powers of three?" Let them run `two-trap`.

## Prerequisites

- Division with remainders.
- Writing a number in a different base.
