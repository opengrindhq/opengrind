## Pattern

A sieve: work out an answer for every number up to the largest one at once, by jumping through the multiples of each divisor.

## Key insight

Don't ask what divides each number. Take a divisor and ask which numbers it divides: they are evenly spaced, so you can jump straight to them.

## Questions that lead there

1. Show `question`. Why does 6 add to the answer, and why does 9 add nothing?
2. How would you find every divisor of one value with no cleverness at all? Show `every-candidate`, then step through it.
3. How many tests is that for 10,000 values near 100,000?
4. You find that 2 divides 10. Which other divisor do you now know?
5. Can both numbers of a pair be above the square root? So where can you stop? Show `partners`, then step through it.
6. What happens at 9, when you test 3?
7. Each value still starts from nothing. Turn it around: which numbers does 3 divide, and how far apart are they?
8. If you had a count and a sum for every number, what would 3 change in them? Show `by-divisor`, then step through it.
9. When is a row final, and why?
10. With both tables filled, what is left to do for each value? Show `look-up`, then step through it.

## Traps

- **Counting a square root twice.** Ask: "When 3 divides 9, how many different divisors have you just found?" Let them run `squares-of-primes`.
- **Adding a repeated value only once.** Ask what each copy in the list is worth. Let them run `copies-all-count`.
- **Taking four or more instead of exactly four.** Ask how many divisors 12 has. Let them run `small-mix-twelves`.
- **Assuming the four come from two different primes.** Ask for the divisors of 8. Let them run `two-prime-cubes`.
- **Stopping the sieve at the square root.** Each turn adds only d, not its partner, so big divisors go missing. Let them run `one-value-fits`.

## Prerequisites

- Remainders, and what it means for one number to divide another.
- Loops inside loops, and arrays read by position.
