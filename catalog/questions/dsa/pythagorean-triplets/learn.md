## Pattern

Fix the largest square as a target, then search for two smaller squares that add up to it, using two pointers over sorted squares.

## Key insight

Every triple has a largest value, and its square must equal the sum of the two smaller squares. Once the squares are sorted, a sum that is too small means the left pick must move up, and a sum that is too large means the right pick must move down. Each target then needs only one walk across the list.

## Questions that lead there

1. Write the check for one triple. Which of the three values has to be the largest?
2. How many triples are there for 1000 values? Is that fast enough?
3. If you fix the largest value as the target, what can you do with the other values?
4. Once the squares are sorted, what does a sum that is too small tell you about the left pick?
5. Does that let you skip any pairs safely?

## Traps

- **Treating the sum as the test.** Ask: 'Are you adding the values, or their squares?' Let them run `sum-trap`.
- **Testing triples only in list order.** Ask: 'Does the list order say which value is the largest?' Let them run `order-trap`.

## Prerequisites

- Sorting a list and reading its values in order.
- Squaring values and comparing them without taking square roots.
