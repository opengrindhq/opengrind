## Pattern

Try each candidate in a fixed range, and count the ones that pass a test on both numbers.

## Key insight

A number that divides both a and b can't be larger than the smaller of them. So the candidates are a short, fixed list, and each one needs only two remainder checks.

## Questions that lead there

1. Can a common factor be larger than the smaller number? Why not?
2. For a candidate x, which checks have to pass for x to count?
3. What happens to the smaller number itself? Can it be a common factor?
4. Take a = 10 and b = 3. Is 2 a common factor? What makes it fail?
5. How many candidates do you check, and how many checks does each one need?

## Traps

- **Checking only one number.** Ask what makes a factor common. Let them run `trap-only-first`.
- **Stopping one short.** Ask whether the smaller number can divide the larger one. Let them run `trap-smaller-divides`.
- **Returning the greatest shared factor instead of how many.** Ask what the question wants back. Let them run `equal-pair`, where the answer is 9 and not 36.

## Prerequisites

- Remainders and the modulo operator.
- Looping over a range of whole numbers.
