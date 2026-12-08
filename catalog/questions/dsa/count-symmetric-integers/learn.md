## Pattern

Brute-force digit property verification across a bounded numerical interval.

## Key insight

With `high <= 10000`, the search space contains at most 10,000 numbers and each number has at most 5 digits. Because checking whether an individual number has equal half-sums takes constant time `O(d)`, iterating over the entire range is enough, with no counting math.

## Questions that lead there

1. How many numbers can be in the range `[low, high]` in the worst case?
2. What are the possible lengths of numbers between 1 and 10000?
3. Which of those lengths are even?
4. How do you extract and sum the first and second halves of a 2-digit or 4-digit number?
5. Is a symmetric number the same as a palindromic number?

## Traps

- **Confusing symmetry with palindromes.** Assuming digits must mirror each other fails on numbers like 1230 in `palindromic-vs-symmetric`.
- **Counting odd-length numbers.** Checking halves around a middle digit fails on `all-odd-digit-range` and `single-number-odd`.
- **Boundary omission.** An off-by-one error where the high endpoint is omitted from the loop fails on `single-number-sym-two-digit`.

## Prerequisites

- Converting integers to strings or extracting digits using arithmetic.
- Range loops in programming languages.
