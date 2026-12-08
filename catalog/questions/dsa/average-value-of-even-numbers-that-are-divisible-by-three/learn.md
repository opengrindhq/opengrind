## Pattern

One pass over a list that filters on a rule and then averages what passes.

## Key insight

Being even and being divisible by 3 together is the same as being divisible by 6. Once you see that, the filter is one test. The average is a total over a count, and an empty count means the answer is 0.

## Questions that lead there

1. How many tests does each number have to pass?
2. Which numbers are divisible by both 2 and 3? Is there one number that each of them is divisible by?
3. What should happen when no number passes?
4. The average is rounded down. What does that do to a remainder?
5. Do you need to keep the numbers, or only a total and a count?

## Traps

- **Averaging the divisible-by-3 numbers and forgetting the even test.** Ask whether 9 is even. Let them run `odd-multiples-of-three`.
- **Averaging the even numbers and forgetting the divisible-by-3 test.** Ask whether 8 is divisible by 3. Let them run `even-not-three`.
- **Rounding up.** Ask what the statement says about the remainder. Let them run `round-down-remainder`.

## Prerequisites

- A single loop with a running total and a count.
- Remainders and integer division.
- Knowing that a number divisible by both 2 and 3 is divisible by 6.
