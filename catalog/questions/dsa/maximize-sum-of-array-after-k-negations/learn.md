## Pattern

Greedy choice with parity-based leftover handling.

## Key insight

Negating negative numbers is strictly beneficial, so always flip the most negative numbers first. Once all elements are non-negative, additional flips can be cancelled out in pairs by repeatedly flipping the same number. If an odd number of flips remains, sacrificing the single element with the smallest absolute value minimizes the total deduction.

## Questions that lead there

1. Which numbers in the array yield the biggest gain when negated?
2. What should you do when you run out of negative numbers but still have operations left?
3. How does the parity (even or odd) of remaining operations affect the array?
4. If one negation must be spent on a non-negative number, which number should you pick?

## Traps

- **Ignoring unused odd k.** Forgetting to flip the smallest absolute value when extra flips remain odd fails `positive-with-odd-k`.
- **Reflipping the first element blindly.** After flipping negative numbers, the original first element might now be very large, failing `large-negative-small-positive`.
- **Missing that zero absorbs a leftover flip.** When zero is present, an odd leftover flip costs nothing, because the smallest absolute value is 0. Tested by `has-zero-odd-k`.

## Prerequisites

- Sorting or min-heap basics.
- Greedy strategy and parity observation.
