## Pattern

Frequency counting with conditional filtering and composite tie-breaking.

## Key insight

We only care about even numbers (`x % 2 == 0`). Using a hash table to record frequencies of even values reduces the problem to finding the maximum element under a tuple comparison `(count, -value)`: higher frequencies are preferred, with smaller values winning ties.

## Questions that lead there

1. Do odd numbers affect the frequency or eligibility of even numbers?
2. Is 0 an even number?
3. How can ties in frequency be resolved cleanly?
4. What should be returned if no even numbers are encountered?

## Traps

- **Picking the largest number in a tie.** The problem specifies returning the smallest number when frequencies tie; test with `tie-break-trap`.
- **Counting odd numbers.** Finding the overall mode of the array and checking if it is even fails when an odd number is more frequent than the best even number; test with `odd-majority-trap`.

## Prerequisites

- Hash map / dictionary operations.
- Modulo arithmetic and parity checks.
