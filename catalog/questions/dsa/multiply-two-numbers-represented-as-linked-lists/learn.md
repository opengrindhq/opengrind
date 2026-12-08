## Pattern

Simulate grade-school multiplication on two lists of digits. Every pair of digits adds into one column, and carries are settled afterwards.

## Key insight

Digits with the same place value always share a column, so you can add every pair into its column first and carry once at the end. The answer can be as long as the two inputs added together.

## Questions that lead there

1. How would you multiply 123 by 45 on paper?
2. Which digits of the first number meet which digits of the second?
3. Which column does a pair land in? How does that depend on where each digit sits?
4. Do you need to carry before every pair is in?
5. How many digits can the answer have, given the two input lengths?
6. What should the answer look like when every digit is zero?

## Traps

- **Dropping the last digit of the product.** Ask: "How many digits can 999 times 999 need?" Let them run `all-nines-square`.
- **Losing the zero product.** Ask what the answer is for 0 times 0. Let them run `zero-by-zero`.
- **Padding zeros in the answer.** Ask whether the zeros in front of a number change its value. Let them run `leading-zeros-input`.

## Prerequisites

- Linked list traversal, reading each node once.
- Carrying in addition, as done on paper.
