## Pattern

Binary search on the answer, with a count of multiples that corrects for the overlap.

## Key insight

The magical numbers up to x are the multiples of a plus the multiples of b, less the multiples of both. That count only grows with x, so the nth magical number is the smallest x that reaches n. The modulus is a detail of the output, not of the search.

## Questions that lead there

1. How many magical numbers are at most 20 when a is 4 and b is 6? How would you count that without listing them?
2. Which numbers did you count twice in question 1?
3. Can the count go down as x grows?
4. So how do you find the smallest x that has at least n magical numbers up to it?
5. Where should the modulus be applied, and why not earlier?

## Traps

- **Counting common multiples twice.** Ask which numbers are multiples of both. Let them run `overlap-counts`.
- **Capping the search at a billion.** Ask how large the answer can get when a and b are big. Let them run `answer-past-a-billion`.
- **Walking or merging one step at a time.** Ask how many steps that takes when n is near a billion. Let them run `dense-large`.

## Prerequisites

- Multiples, and the lcm of two numbers.
- Inclusion-exclusion for counting.
- Binary search over a range of integers.
