## Pattern

Decide something once for every value, keep a running total of it, and answer each range with one subtraction. The primes come from the Sieve of Eratosthenes, and the running totals are prefix sums.

## Key insight

Whether a number qualifies never depends on the query. So decide it once for every number up to 8000. The count for a range is the total at its right end minus the total one before its left end.

## Questions that lead there

1. Show `question`. Which two checks does a number have to pass?
2. How would you check one number, with no cleverness at all?
3. Show `two-checks`, then step through it. Before 59 and 71, ask: does this one count? Which digit decides it?
4. A prime near 8000 takes almost 8,000 divisions. What happens when 100 queries all cover the full range?
5. Does the result for 53 change from one query to the next? So when could you work it out?
6. Once you know that 2 is prime, what do you know about every later even number? Show `strike-out` and step through it.
7. Why does 3 start at 9? Why does nothing happen for 7?
8. Now you know which numbers qualify. How would you count them in a range without walking it?
9. Show `running-total` and step to 4. Why does the total stay the same there?
10. Show `subtract`. The total at 80 is 8. Which numbers in it are too small, and which total counts exactly those?
11. Show `left-end`. For 23 to 23, which total has to be taken away: the one at 23, or the one before it?

## Traps

- **The digit 1.** Ask whether 1 is a prime number, and so whether it is a prime digit. Let them run `one-digit-trap`.
- **Only the first digit.** Ask what the last digit of 29 is. Let them run `first-digit-trap`.
- **Losing the left end.** Ask whether the range 23 to 23 contains 23. Let them run `left-end-trap`.
- **Testing every number for every query.** Ask how many times the same number is tested. Let them run `repeated-full`.

## Prerequisites

- What a prime and a multiple are, and how to test one number.
- Reading the digits of a number.
- An array with one place for each number.
