## Pattern

Test each candidate on its own. The range is small, so the direct check is the right plan.

## Key insight

The rule is about the digits of one number, so each number can be judged without looking at any other. The cost depends only on the digit count, which is at most five.

## Questions that lead there

1. What decides whether one single number is self-dividing?
2. How many numbers are in the range at the largest limit?
3. How would you get the digits of one number, one at a time?
4. What should happen if one of those digits is zero?
5. Can you judge each number in the range without looking at the others?

## Traps

- **Zero digits.** Ask what dividing by zero would mean. Let them run `zero-digit-trap`.
- **Only the units digit.** Ask whether one digit is enough, or whether every digit has to divide the number. Let them run `last-digit-trap`.
- **Right end left out.** Ask whether the right end belongs to the range. Let them run `single-yes`.

## Prerequisites

- Division with remainders.
- Loops over a range of whole numbers.
