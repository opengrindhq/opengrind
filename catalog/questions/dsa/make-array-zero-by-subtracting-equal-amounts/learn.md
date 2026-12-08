## Pattern

Reduction invariant: transforming a multi-step greedy simulation into counting equivalence classes of values.

## Key insight

Subtracting the smallest positive value `x` from all positive numbers turns every instance of `x` into zero and preserves the relative differences between all other elements. Since each operation eliminates exactly one distinct positive value, the answer is simply the number of unique positive integers in the input.

## Questions that lead there

1. What choice of `x` eliminates the most numbers in a single subtraction step?
2. When you subtract the smallest positive number from two identical numbers, do they stay identical?
3. Can a single operation eliminate two different positive values at once?
4. How many distinct positive values are eliminated in each optimal step?
5. Do zeros in the initial array require any operations?

## Traps

- **Counting zeros.** Adding 0 to the set of unique values overcounts by one on `trap-counting-zeros` and `single-zero`.
- **Assuming step size is one.** Subtracting only 1 instead of the smallest positive value fails on `all-equal-positive`.
- **Counting every positive element.** Counting repeated values separately instead of once overcounts, and fails on `all-equal-positive`.

## Prerequisites

- Hash sets for finding unique elements.
- Greedy exchange arguments.
