## Pattern

Turn the signs into a split: the numbers with a plus sign against the rest. Then count the ways to reach one fixed total with a table.

## Key insight

Call the plus side P and the minus side N. Then P + N is the total of the numbers and P − N is the target. The target fixes P, so the question becomes how many ways some of the numbers add up to exactly P. Each number is either used or not.

## Questions that lead there

1. How many sign choices are there for n numbers?
2. If you flip the sign of one number, how does the final total change?
3. Call the plus side P and the minus side N. What is P plus N? What is P minus N?
4. Given those two facts, what must P be?
5. Which numbers can go on the plus side so that they add up to P?
6. How could you count those choices one number at a time, without listing them?

## Traps

- **Odd totals.** Ask: "Can the signs ever reach the target when the total plus the target is odd?" Let them run `parity-slip`.
- **Zeros.** Ask: "How many different expressions does a zero add?" Let them run `zero-and-one`.
- **Counting the target directly.** Ask: "Does the target itself have to be a sum of some of the numbers?" Let them run `negative-target`.
- **Using a number twice.** Ask: "In which direction should the table be filled, and why?" Let them run `many-ways`.

## Prerequisites

- Recursion over a list, and the idea of trying choices.
- Filling a one-dimensional table from smaller entries.
- Two equations with two unknowns.
