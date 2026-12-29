## Pattern

Greedy: walk from the right, carrying one limit that the next number must fit under. A sieve makes each number's second value a single lookup.

## Key insight

One operation always leaves a number's smallest prime factor, and a prime never changes. So each number has only two possible values. Keep it whenever it fits under the limit: that is free, and it leaves the highest limit for the numbers on its left.

## Questions that lead there

1. Show `question`. What does one operation do to the 8? What would it do to the 3 and the 9?
2. Write the divisors of 30 in pairs. Which pair holds the greatest proper divisor? Show `two-values` one stage at a time.
3. What does a second operation do? So how many different values can one number end with?
4. Which number in the array can you settle without looking at any other? What does it tell you about the one before it?
5. A number already fits under the limit. What would dividing it cost, and what would it do to the limit?
6. A number is over the limit. What choices are left, and when is there no answer?
7. Put it together. Show `walk`, then step through it, asking for the new limit before each step.
8. How do you find the smallest prime factor of one number? When can you stop trying? Show `try-divisors`, then step through it.
9. How much work is that for 100,000 copies of a prime near a million?
10. What if each divisor marked its own multiples instead? In which order should they go, so the smallest is the one that stays? Show `sieve-table`, then step through it.
11. Show `dead-end`, then step through it. Why could no other choice have saved this row?

## Traps

- **Dividing a number that already fits.** Ask: "Did this array need any operation at all?" Let them run `needless-drop-trap`.
- **Starting from the front.** The first number is kept before we know what comes after it. Let them run `square-chain`.
- **Refusing equal neighbours.** Ask what non-decreasing allows. Let them run `ones-all`.
- **Turning a prime into 1.** Ask what the greatest proper divisor of 7 is, and what is left after dividing by it. Let them run `descending-primes`.
- **Keeping the old value as the limit after an operation.** Ask: "Which value does the number on the left now sit beside?" Let them run `repeats-of-nine`.
- **Running the sieve's divisors upward.** The last one to write is then not the smallest. Let them run `example-2`.

## Prerequisites

- Divisors, primes, and checking divisibility with a remainder.
- A single pass over an array, in either direction.
- The idea of a sieve helps, but the lesson builds it.
