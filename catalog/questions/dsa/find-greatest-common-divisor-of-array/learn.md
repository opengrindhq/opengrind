## Pattern

Reduce a pair of numbers to a common divisor by repeatedly replacing them with a smaller pair that has the same divisor.

## Key insight

Only the smallest and largest values matter. Their greatest common divisor is the same as the greatest common divisor of the pair obtained by replacing the larger value with its remainder when divided by the smaller. Repeating this shrinks the pair quickly.

## Questions that lead there

1. Which two values in the list decide the answer? Find them with one pass.
2. If you count down from the smaller value, when do you have your answer?
3. If the larger value leaves a remainder when divided by the smaller, does a common divisor of the two still divide the new pair?
4. When does the remainder reach zero, and what is left?

## Traps

- **Using every value.** Ask which values the question names. Let them run `shared-middle`.
- **Using the first and last entries.** Ask whether the list is sorted. Let them run `far-ends`.

## Prerequisites

- Integer remainders.
- A single pass over an array to find its smallest and largest values.
