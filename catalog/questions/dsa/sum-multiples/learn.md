## Pattern

A sum over the numbers that pass a divisibility test, where each number must be counted exactly once.

## Key insight

Each divisor has its own family of multiples, and each family has a sum you can write down. Families overlap, so the overlaps have to be taken out once.

## Questions that lead there

1. Write the scan from 1 to n out loud. Which numbers does it add, and which does it skip?
2. Pick n = 15. Which numbers qualify, and does any of them qualify twice?
3. If you add the multiples of 3 and the multiples of 5 separately, what happens to 15?
4. How do you find the sum of the multiples of 3 up to n without listing them?
5. How many times is a number divisible by 105 counted by the three families, and how many times is it taken away?

## Traps

- **Counting the overlaps twice.** Ask: "Which numbers did you add more than once?" Let them run `thirty`.
- **Leaving out 7.** Ask: "Does 49 qualify, and on which divisor?" Let them run `forty-nine`.
- **Dropping the top of the range.** Ask: "Is n itself in the range?" Let them run `twelve`.

## Prerequisites

- Loops and the remainder operator.
- The sum of the first m whole numbers, m times (m + 1) over 2.
